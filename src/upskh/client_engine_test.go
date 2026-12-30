package upskh

import (
	"encoding/base64"
	"strings"
	"sync"
	"testing"
	"time"
)

type clientTestSender struct {
	mu   sync.Mutex
	cmds []string
}

func (f *clientTestSender) SendTo(_ int, cmd string) error {
	f.mu.Lock()
	f.cmds = append(f.cmds, cmd)
	f.mu.Unlock()
	return nil
}

func (f *clientTestSender) list() []string {
	f.mu.Lock()
	defer f.mu.Unlock()
	out := make([]string, len(f.cmds))
	copy(out, f.cmds)
	return out
}

func TestEncodeClientWireBase64(t *testing.T) {
	cfg := DefaultConfig(1)
	cfg.UseClientEngine = true
	cfg.FarmMode = "private_ticket"
	cfg.Planet = "namec"
	cfg.MapID = 11
	cfg.MinStarKeep = 4
	cfg.OnBoxFull = "stop_at_home"
	cfg.AutoBuyGoldBar = true
	cfg.MinGoldForBar = 600000000
	cfg.MinGemKeep = 250
	cfg.GemLockType = "pink"

	b64 := EncodeClientWireBase64(cfg)
	rawBytes, err := base64.StdEncoding.DecodeString(b64)
	if err != nil {
		t.Fatalf("DecodeString lỗi: %v", err)
	}
	wire := string(rawBytes)
	for _, want := range []string{
		"mode=private_ticket",
		"planet=namec",
		"map=11",
		"mstar=4",
		"boxfull=stop_at_home",
		"buy_bar=1",
		"bar_gold=600000000",
		"min_gem=250",
		"gem_lock=pink",
		"buy_tdlt=0",
		"buy_charm=0",
	} {
		if !strings.Contains(wire, want) {
			t.Fatalf("wire thiếu %q: %s", want, wire)
		}
	}
}

func TestClientEngineSkhPushesCfgStartAndStop(t *testing.T) {
	sender := &clientTestSender{}
	mgr := NewManager(sender, nil)
	mgr.timings = workerTimings{
		stepDelay:        5 * time.Millisecond,
		tickUnit:         15 * time.Millisecond,
		gomapCooldown:    30 * time.Millisecond,
		zeroSessionGrace: 60 * time.Millisecond,
	}

	cfg := DefaultConfig(2)
	cfg.UseClientEngine = true
	cfg.Planet = "xayda"
	cfg.MapID = 17
	if _, err := mgr.Start(cfg); err != nil {
		t.Fatalf("Start lỗi: %v", err)
	}
	time.Sleep(50 * time.Millisecond)
	mgr.Stop(2)

	cmds := sender.list()
	if len(cmds) < 4 {
		t.Fatalf("thiếu lệnh client engine: %v", cmds)
	}
	if !strings.HasPrefix(cmds[0], "skh_cfg ") {
		t.Fatalf("lệnh đầu phải là skh_cfg, got %q", cmds[0])
	}
	if cmds[1] != CmdSkhStart {
		t.Fatalf("lệnh 2 phải là skh_start, got %q", cmds[1])
	}
	joined := strings.Join(cmds, "|")
	if !strings.Contains(joined, CmdSkhStop) || !strings.Contains(joined, CmdTanSatOff) {
		t.Fatalf("khi dừng phải gửi skh_stop và tansat_off: %v", cmds)
	}
}
