// Package upskh triển khai tự động Up Sét Kích Hoạt (SKH) độc lập cho từng phiên game hoặc toàn bộ phiên.
// File worker.go định nghĩa cấu hình, bản đồ hành tinh và vòng lặp chạy goroutine có hủy an toàn.
// Hàm chính: DefaultConfig, PlanetMapID, runWorker.
package upskh

import (
	"context"
	"encoding/base64"
	"fmt"
	"strings"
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
	CmdSkhStart   = "skh_start"
	CmdSkhStop    = "skh_stop"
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
	Planet                string `json:"planet"`                // "auto", "trai_dat", "namec", "xayda", "custom"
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

	// Nâng cấp Auto Up SKH full engine phía Unity Client (port 1-1 từ auto-skh v2.6.1, giữ nguyên AutoTrainModule)
	UseClientEngine      bool   `json:"useClientEngine"`
	FarmMode             string `json:"farmMode"`     // "tdlt" | "normal" | "private_ticket"
	ZoneStrategy         string `json:"zoneStrategy"` // "empty" | "fixed" | "stay"
	FixedZoneID          int    `json:"fixedZoneId"`
	MaxPlayersInZone     int    `json:"maxPlayersInZone"`
	NoExpSwitchSec       int    `json:"noExpSwitchSec"`
	KeepSkh              bool   `json:"keepSkh"`
	MinStarKeep          int    `json:"minStarKeep"`
	AutoStoreHome        bool   `json:"autoStoreHome"`
	OnBoxFull            string `json:"onBoxFull"` // "keep_farming" | "stop_at_home"
	AutoSellTrash        bool   `json:"autoSellTrash"`
	SellItemIDs          string `json:"sellItemIds"`
	AutoUseTdlt          bool   `json:"autoUseTdlt"`
	AutoReviveHome       bool   `json:"autoReviveHome"`
	ReviveWithGem        bool   `json:"reviveWithGem"`
	AutoBeanHp           int    `json:"autoBeanHp"`
	AutoBeanMp           int    `json:"autoBeanMp"`
	AutoPurpleGrape      int    `json:"autoPurpleGrape"`
	AutoAskClanBean      bool   `json:"autoAskClanBean"`
	AutoBuyGoldBar       bool   `json:"autoBuyGoldBar"`
	MinGoldForBar        int64  `json:"minGoldForBar"`
	AutoBuyTdlt          bool   `json:"autoBuyTdlt"`
	TdltPackID           int    `json:"tdltPackId"` // 521 | 1523 | 1524
	TdltQty              int    `json:"tdltQty"`
	AutoBuyClover        bool   `json:"autoBuyClover"`
	CloverQty            int    `json:"cloverQty"`
	AutoBuyPrivateTicket bool   `json:"autoBuyPrivateTicket"`
	TicketQty            int    `json:"ticketQty"`
	AutoBuyTitle         bool   `json:"autoBuyTitle"`
	AutoBuyCharm         bool   `json:"autoBuyCharm"`
	CharmDuration        string `json:"charmDuration"` // "1h" | "8h" | "1m"
	MinGemKeep           int    `json:"minGemKeep"`
	GemLockType          string `json:"gemLockType"` // "green" | "pink" | "total"
}

// DefaultConfig trả về cấu hình chuẩn Auto Up SKH (mọi cờ mua shop/ngọc mặc định TẮT).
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
		UseClientEngine:       false,
		FarmMode:              "tdlt",
		ZoneStrategy:          "empty",
		FixedZoneID:           0,
		MaxPlayersInZone:      2,
		NoExpSwitchSec:        45,
		KeepSkh:               true,
		MinStarKeep:           3,
		AutoStoreHome:         true,
		OnBoxFull:             "keep_farming",
		AutoSellTrash:         true,
		AutoUseTdlt:           true,
		AutoReviveHome:        true,
		ReviveWithGem:         false,
		AutoBeanHp:            35,
		AutoBeanMp:            25,
		AutoPurpleGrape:       20,
		AutoAskClanBean:       false,
		AutoBuyGoldBar:        false,
		MinGoldForBar:         550000000,
		AutoBuyTdlt:           false,
		TdltPackID:            1524,
		TdltQty:               1,
		AutoBuyClover:         false,
		CloverQty:             1,
		AutoBuyPrivateTicket:  false,
		TicketQty:             1,
		AutoBuyTitle:          false,
		AutoBuyCharm:          false,
		CharmDuration:         "1h",
		MinGemKeep:            100,
		GemLockType:           "green",
	}
}

func b01(v bool) string {
	if v {
		return "1"
	}
	return "0"
}

// EncodeClientWireBase64 mã hóa Config thành chuỗi Base64 k=v;... khớp 1-1 AutoSkhProfile.FromBase64Wire trong C#.
func EncodeClientWireBase64(cfg Config) string {
	mode := strings.TrimSpace(cfg.FarmMode)
	if mode == "" {
		if cfg.UsePrivateTicket {
			mode = "private_ticket"
		} else {
			mode = "tdlt"
		}
	}
	planet := strings.TrimSpace(cfg.Planet)
	if planet == "" {
		planet = "auto"
	}
	zstrat := strings.TrimSpace(cfg.ZoneStrategy)
	if zstrat == "" {
		if cfg.AutoSwitchZone {
			zstrat = "empty"
		} else {
			zstrat = "stay"
		}
	}
	boxFull := cfg.OnBoxFull
	if boxFull != "stop_at_home" {
		boxFull = "keep_farming"
	}
	charmDur := cfg.CharmDuration
	if charmDur != "8h" && charmDur != "1m" {
		charmDur = "1h"
	}
	gemLock := cfg.GemLockType
	if gemLock != "pink" && gemLock != "total" {
		gemLock = "green"
	}
	tdltPack := cfg.TdltPackID
	if tdltPack != 521 && tdltPack != 1523 && tdltPack != 1524 {
		tdltPack = 1524
	}
	minBar := cfg.MinGoldForBar
	if minBar < 500000000 {
		minBar = 550000000
	}
	parts := []string{
		"mode=" + mode,
		"planet=" + planet,
		fmt.Sprintf("map=%d", cfg.MapID),
		"zstrat=" + zstrat,
		fmt.Sprintf("fzone=%d", cfg.FixedZoneID),
		fmt.Sprintf("maxp=%d", cfg.MaxPlayersInZone),
		fmt.Sprintf("noexp=%d", cfg.NoExpSwitchSec),
		"kskh=" + b01(cfg.KeepSkh),
		fmt.Sprintf("mstar=%d", cfg.MinStarKeep),
		"store=" + b01(cfg.AutoStoreHome),
		"boxfull=" + boxFull,
		"sell=" + b01(cfg.AutoSellTrash),
		"sell_ids=" + strings.ReplaceAll(strings.TrimSpace(cfg.SellItemIDs), ";", ","),
		"atk=" + b01(cfg.AutoAttack),
		"clover=" + b01(cfg.UseClover),
		"tdlt=" + b01(cfg.AutoUseTdlt),
		"rev_home=" + b01(cfg.AutoReviveHome),
		"rev_gem=" + b01(cfg.ReviveWithGem),
		fmt.Sprintf("bean_hp=%d", cfg.AutoBeanHp),
		fmt.Sprintf("bean_mp=%d", cfg.AutoBeanMp),
		fmt.Sprintf("grape=%d", cfg.AutoPurpleGrape),
		"clan_bean=" + b01(cfg.AutoAskClanBean),
		"buy_bar=" + b01(cfg.AutoBuyGoldBar),
		fmt.Sprintf("bar_gold=%d", minBar),
		"buy_tdlt=" + b01(cfg.AutoBuyTdlt),
		fmt.Sprintf("tdlt_pack=%d", tdltPack),
		fmt.Sprintf("tdlt_qty=%d", maxInt(cfg.TdltQty, 1)),
		"buy_clover=" + b01(cfg.AutoBuyClover),
		fmt.Sprintf("clover_qty=%d", maxInt(cfg.CloverQty, 1)),
		"buy_ticket=" + b01(cfg.AutoBuyPrivateTicket),
		fmt.Sprintf("ticket_qty=%d", maxInt(cfg.TicketQty, 1)),
		"buy_title=" + b01(cfg.AutoBuyTitle),
		"buy_charm=" + b01(cfg.AutoBuyCharm),
		"charm_dur=" + charmDur,
		fmt.Sprintf("min_gem=%d", cfg.MinGemKeep),
		"gem_lock=" + gemLock,
	}
	return base64.StdEncoding.EncodeToString([]byte(strings.Join(parts, ";")))
}

func maxInt(v, floor int) int {
	if v < floor {
		return floor
	}
	return v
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

	if cfg.UseClientEngine {
		runClientSkhWorker(ctx, cfg, sender, reader, timings)
		return
	}
	if reader == nil {
		runLegacyWorker(ctx, cfg, sender, timings)
		return
	}
	runStateDrivenWorker(ctx, cfg, sender, reader, timings)
}

// runClientSkhWorker đẩy profile AutoSkhProfile đầy đủ xuống Unity Client (AutoSkhModule)
// và giữ đồng bộ nếu có tab mới kết nối khi SessionID == 0.
func runClientSkhWorker(ctx context.Context, cfg Config, sender CommandSender, reader StateReader, timings workerTimings) {
	wire := EncodeClientWireBase64(cfg)
	cfgCmd := "skh_cfg " + wire
	pushed := make(map[int]bool)

	pushSession := func(sid int) bool {
		if ctx.Err() != nil {
			return false
		}
		if err := sender.SendTo(sid, cfgCmd); err != nil {
			return false
		}
		if !sleepCtx(ctx, timings.stepDelay) {
			return false
		}
		if err := sender.SendTo(sid, CmdSkhStart); err != nil {
			return false
		}
		pushed[sid] = true
		return true
	}

	if cfg.SessionID > 0 {
		if !pushSession(cfg.SessionID) {
			return
		}
	} else if reader == nil {
		if !pushSession(0) {
			return
		}
	}

	tickUnit := timings.tickUnit
	if tickUnit <= 0 {
		tickUnit = time.Second
	}
	ticker := time.NewTicker(tickUnit)
	defer ticker.Stop()
	var zeroSince time.Time

	syncAll := func(now time.Time) bool {
		if ctx.Err() != nil {
			return false
		}
		if reader == nil {
			return true
		}
		if cfg.SessionID == 0 {
			if reader.SessionCount() == 0 {
				if zeroSince.IsZero() {
					zeroSince = now
				} else if now.Sub(zeroSince) >= timings.zeroSessionGrace {
					return false
				}
				return true
			}
			zeroSince = time.Time{}
		}
		states := reader.SessionStates()
		alive := make(map[int]bool, len(states))
		for _, s := range states {
			alive[s.ID] = true
			if cfg.SessionID > 0 && s.ID != cfg.SessionID {
				continue
			}
			if !pushed[s.ID] {
				if !pushSession(s.ID) && cfg.SessionID > 0 {
					return false
				}
			}
		}
		for id := range pushed {
			if id > 0 && !alive[id] {
				delete(pushed, id)
				if cfg.SessionID > 0 && id == cfg.SessionID {
					return false
				}
			}
		}
		return true
	}

	if !syncAll(time.Now()) {
		return
	}
	for {
		select {
		case <-ctx.Done():
			return
		case now := <-ticker.C:
			if !syncAll(now) {
				return
			}
		}
	}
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
