// Package upskh triển khai tự động Up Sét Kích Hoạt (SKH) độc lập cho từng phiên game hoặc toàn bộ phiên.
// File worker.go định nghĩa cấu hình, bản đồ hành tinh và vòng lặp chạy goroutine có hủy an toàn.
// Hàm chính: DefaultConfig, PlanetMapID, runWorker.
package upskh

import (
	"context"
	"fmt"
	"time"
)

const (
	MapTraiDat = 3  // Đồi hoa cúc
	MapNamec   = 11 // Thung lũng Namếc
	MapXayda   = 17 // Rừng cọ

	ItemCo4La     = "item 1635"
	ItemVeRiengTu = "item 1825"
	CmdTanSat     = "tansat_on"
	CmdTanSatOff  = "tansat_off"
	CmdHoiSinh    = "hs"
	MaxCycleZones = 20
)

// CommandSender trừu tượng hóa nơi gửi lệnh Socket để tách hẳn upskh khỏi nội bộ gói socket.
type CommandSender interface {
	SendTo(sessionID int, cmd string) error
}

// SessionSnapshot lưu trạng thái tối thiểu của 1 phiên game để vòng lặp Up SKH quyết định theo trạng thái.
type SessionSnapshot struct {
	ID     int
	MapID  int
	ZoneID int
	HP     int64
	MaxHP  int64
}

// StateReader cung cấp trạng thái các phiên đang kết nối mà không phụ thuộc gói socket.
type StateReader interface {
	SessionStates() []SessionSnapshot
	SessionCount() int
}

// Config chứa toàn bộ tùy chọn Auto Up SKH cho 1 phiên (sessionID = 0 nghĩa là tất cả phiên).
type Config struct {
	SessionID             int    `json:"sessionId"`
	Planet                string `json:"planet"`                // "trai_dat", "namec", "xayda", "custom"
	MapID                 int    `json:"mapId"`                 // Map ID cụ thể
	UseClover             bool   `json:"useClover"`             // Dùng Cỏ 4 lá (item 1635)
	CloverIntervalSec     int    `json:"cloverIntervalSec"`     // Mặc định 600s
	UsePrivateTicket      bool   `json:"usePrivateTicket"`      // Dùng Vé riêng tư (item 1825)
	TicketIntervalSec     int    `json:"ticketIntervalSec"`     // Mặc định 900s
	AutoAttack            bool   `json:"autoAttack"`            // Bật Tàn sát (tansat_on)
	AutoSwitchZone        bool   `json:"autoSwitchZone"`        // Tự đổi khu 0..19
	SwitchZoneIntervalSec int    `json:"switchZoneIntervalSec"` // Mặc định 60s
	AutoRevive            bool   `json:"autoRevive"`            // Tự hồi sinh (hs)
	ReviveIntervalSec     int    `json:"reviveIntervalSec"`     // Mặc định 10s
}

// DefaultConfig trả về cấu hình chuẩn Auto Up SKH v2.0.0.
func DefaultConfig(sessionID int) Config {
	return Config{
		SessionID:             sessionID,
		Planet:                "trai_dat",
		MapID:                 MapTraiDat,
		UseClover:             true,
		CloverIntervalSec:     600,
		UsePrivateTicket:      false,
		TicketIntervalSec:     900,
		AutoAttack:            true,
		AutoSwitchZone:        true,
		SwitchZoneIntervalSec: 60,
		AutoRevive:            true,
		ReviveIntervalSec:     10,
	}
}

// ResolveMapID suy ra Map ID chính xác từ lựa chọn hành tinh hoặc Map ID tùy chỉnh.
func ResolveMapID(cfg Config) int {
	switch cfg.Planet {
	case "trai_dat":
		return MapTraiDat
	case "namec":
		return MapNamec
	case "xayda":
		return MapXayda
	default:
		if cfg.MapID >= 0 {
			return cfg.MapID
		}
		return MapTraiDat
	}
}

func normalizeIntervals(cfg *Config) {
	if cfg.CloverIntervalSec <= 0 {
		cfg.CloverIntervalSec = 600
	}
	if cfg.TicketIntervalSec <= 0 {
		cfg.TicketIntervalSec = 900
	}
	if cfg.SwitchZoneIntervalSec <= 0 {
		cfg.SwitchZoneIntervalSec = 60
	}
	if cfg.ReviveIntervalSec <= 0 {
		cfg.ReviveIntervalSec = 10
	}
}

// workerTimings cho phép unit test thay đổi chu kỳ nhanh mà không phải đợi hàng trăm giây.
type workerTimings struct {
	stepDelay        time.Duration
	tickUnit         time.Duration
	gomapCooldown    time.Duration
	zeroSessionGrace time.Duration
}

func defaultTimings() workerTimings {
	return workerTimings{
		stepDelay:        350 * time.Millisecond,
		tickUnit:         time.Second,
		gomapCooldown:    5 * time.Second,
		zeroSessionGrace: 5 * time.Second,
	}
}

type sessionTrack struct {
	armed        bool
	zoneIdx      int
	lastGomapAt  time.Time
	lastReviveAt time.Time
	lastCloverAt time.Time
	lastTicketAt time.Time
	lastZoneAt   time.Time
}

func runWorker(ctx context.Context, cfg Config, sender CommandSender, reader StateReader, timings workerTimings, onStop func()) {
	defer onStop()

	if reader == nil {
		runLegacyWorker(ctx, cfg, sender, timings)
		return
	}
	runStateDrivenWorker(ctx, cfg, sender, reader, timings)
}

func runLegacyWorker(ctx context.Context, cfg Config, sender CommandSender, timings workerTimings) {
	mapID := ResolveMapID(cfg)
	sendStep := func(cmd string) bool {
		if ctx.Err() != nil {
			return false
		}
		if err := sender.SendTo(cfg.SessionID, cmd); err != nil {
			return false
		}
		return sleepCtx(ctx, timings.stepDelay)
	}

	// Bước khởi động: đi tới map, ăn vật phẩm kích hoạt và bật tàn sát.
	if !sendStep(fmt.Sprintf("gomap %d", mapID)) {
		return
	}
	if cfg.UseClover && !sendStep(ItemCo4La) {
		return
	}
	if cfg.UsePrivateTicket && !sendStep(ItemVeRiengTu) {
		return
	}
	if cfg.AutoAttack && !sendStep(CmdTanSat) {
		return
	}

	if !cfg.AutoRevive && !cfg.UseClover && !cfg.UsePrivateTicket && !cfg.AutoSwitchZone {
		return
	}

	ticker := time.NewTicker(timings.tickUnit)
	defer ticker.Stop()

	elapsed := 0
	zoneIdx := 0
	for {
		select {
		case <-ctx.Done():
			return
		case <-ticker.C:
			elapsed++
			if cfg.AutoRevive && elapsed%cfg.ReviveIntervalSec == 0 {
				if err := sender.SendTo(cfg.SessionID, CmdHoiSinh); err != nil {
					return
				}
			}
			if cfg.UseClover && elapsed%cfg.CloverIntervalSec == 0 {
				if err := sender.SendTo(cfg.SessionID, ItemCo4La); err != nil {
					return
				}
			}
			if cfg.UsePrivateTicket && elapsed%cfg.TicketIntervalSec == 0 {
				if err := sender.SendTo(cfg.SessionID, ItemVeRiengTu); err != nil {
					return
				}
			}
			if cfg.AutoSwitchZone && elapsed%cfg.SwitchZoneIntervalSec == 0 {
				zoneIdx = (zoneIdx + 1) % MaxCycleZones
				if err := sender.SendTo(cfg.SessionID, fmt.Sprintf("zone %d", zoneIdx)); err != nil {
					return
				}
			}
		}
	}
}

func runStateDrivenWorker(ctx context.Context, cfg Config, sender CommandSender, reader StateReader, timings workerTimings) {
	targetMapID := ResolveMapID(cfg)
	tracks := make(map[int]*sessionTrack)
	var zeroSince time.Time

	tickUnit := timings.tickUnit
	if tickUnit <= 0 {
		tickUnit = time.Second
	}
	reviveInterval := time.Duration(cfg.ReviveIntervalSec) * tickUnit
	cloverInterval := time.Duration(cfg.CloverIntervalSec) * tickUnit
	ticketInterval := time.Duration(cfg.TicketIntervalSec) * tickUnit
	zoneInterval := time.Duration(cfg.SwitchZoneIntervalSec) * tickUnit
	isOneShot := cfg.SessionID > 0 && !cfg.AutoRevive && !cfg.UseClover && !cfg.UsePrivateTicket && !cfg.AutoSwitchZone

	evaluate := func(now time.Time) bool {
		if ctx.Err() != nil {
			return false
		}
		if cfg.SessionID == 0 {
			if reader.SessionCount() == 0 {
				if zeroSince.IsZero() {
					zeroSince = now
				} else if now.Sub(zeroSince) >= timings.zeroSessionGrace {
					return false
				}
				for id := range tracks {
					delete(tracks, id)
				}
				return true
			}
			zeroSince = time.Time{}
		}

		states := reader.SessionStates()
		seen := make(map[int]bool, len(states))
		for _, s := range states {
			if cfg.SessionID > 0 && s.ID != cfg.SessionID {
				continue
			}
			seen[s.ID] = true
			tr, ok := tracks[s.ID]
			if !ok {
				tr = &sessionTrack{}
				tracks[s.ID] = tr
			}

			if s.MapID < 0 {
				continue
			}
			if s.MapID != targetMapID {
				if tr.armed {
					tr.armed = false
					if err := sender.SendTo(s.ID, CmdTanSatOff); err != nil && cfg.SessionID > 0 {
						return false
					}
				}
				if cfg.AutoRevive && s.MaxHP > 0 && s.HP <= 0 {
					if tr.lastReviveAt.IsZero() || now.Sub(tr.lastReviveAt) >= reviveInterval {
						if err := sender.SendTo(s.ID, CmdHoiSinh); err != nil {
							if cfg.SessionID > 0 {
								return false
							}
							continue
						}
						tr.lastReviveAt = now
					}
				}
				if tr.lastGomapAt.IsZero() || now.Sub(tr.lastGomapAt) >= timings.gomapCooldown {
					if err := sender.SendTo(s.ID, fmt.Sprintf("gomap %d", targetMapID)); err != nil {
						if cfg.SessionID > 0 {
							return false
						}
						continue
					}
					tr.lastGomapAt = now
				}
				continue
			}

			// Đang ở đúng targetMapID
			if !tr.armed {
				armFailed := false
				if cfg.UseClover {
					armNow := time.Now()
					if tr.lastCloverAt.IsZero() || armNow.Sub(tr.lastCloverAt) >= cloverInterval {
						if err := sender.SendTo(s.ID, ItemCo4La); err != nil {
							armFailed = true
						} else {
							tr.lastCloverAt = armNow
							if !sleepCtx(ctx, timings.stepDelay) {
								return false
							}
						}
					}
				}
				if !armFailed && cfg.UsePrivateTicket {
					armNow := time.Now()
					if tr.lastTicketAt.IsZero() || armNow.Sub(tr.lastTicketAt) >= ticketInterval {
						if err := sender.SendTo(s.ID, ItemVeRiengTu); err != nil {
							armFailed = true
						} else {
							tr.lastTicketAt = armNow
							if !sleepCtx(ctx, timings.stepDelay) {
								return false
							}
						}
					}
				}
				if !armFailed && cfg.AutoAttack {
					if err := sender.SendTo(s.ID, CmdTanSat); err != nil {
						armFailed = true
					} else if !sleepCtx(ctx, timings.stepDelay) {
						return false
					}
				}
				if armFailed {
					if cfg.SessionID > 0 {
						return false
					}
					continue
				}
				tr.armed = true
				tr.lastGomapAt = time.Time{}
				tr.lastZoneAt = now
				if isOneShot {
					return false
				}
				continue
			}

			// Đã kích hoạt trên targetMapID: thực hiện chu kỳ bảo trì
			if cfg.AutoRevive && s.MaxHP > 0 && s.HP <= 0 {
				if tr.lastReviveAt.IsZero() || now.Sub(tr.lastReviveAt) >= reviveInterval {
					if err := sender.SendTo(s.ID, CmdHoiSinh); err != nil {
						if cfg.SessionID > 0 {
							return false
						}
						continue
					}
					tr.lastReviveAt = now
				}
			}
			if cfg.UseClover && now.Sub(tr.lastCloverAt) >= cloverInterval {
				if err := sender.SendTo(s.ID, ItemCo4La); err != nil {
					if cfg.SessionID > 0 {
						return false
					}
					continue
				}
				tr.lastCloverAt = now
			}
			if cfg.UsePrivateTicket && now.Sub(tr.lastTicketAt) >= ticketInterval {
				if err := sender.SendTo(s.ID, ItemVeRiengTu); err != nil {
					if cfg.SessionID > 0 {
						return false
					}
					continue
				}
				tr.lastTicketAt = now
			}
			if cfg.AutoSwitchZone && now.Sub(tr.lastZoneAt) >= zoneInterval {
				tr.zoneIdx = (tr.zoneIdx + 1) % MaxCycleZones
				if err := sender.SendTo(s.ID, fmt.Sprintf("zone %d", tr.zoneIdx)); err != nil {
					if cfg.SessionID > 0 {
						return false
					}
					continue
				}
				tr.lastZoneAt = now
			}
		}

		for id := range tracks {
			if !seen[id] {
				delete(tracks, id)
			}
		}
		return true
	}

	if !evaluate(time.Now()) {
		return
	}

	ticker := time.NewTicker(tickUnit)
	defer ticker.Stop()

	for {
		select {
		case <-ctx.Done():
			return
		case now := <-ticker.C:
			if !evaluate(now) {
				return
			}
		}
	}
}

func sleepCtx(ctx context.Context, d time.Duration) bool {
	if d <= 0 {
		return ctx.Err() == nil
	}
	timer := time.NewTimer(d)
	defer timer.Stop()
	select {
	case <-ctx.Done():
		return false
	case <-timer.C:
		return true
	}
}
