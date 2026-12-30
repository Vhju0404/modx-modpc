// File telemetry.go phân tích báo cáo thời gian thực từ ModX_Game.exe (STATE, BOSS_FOUND, CMD_ERR)
// và hỗ trợ tự động gọi cả dàn cùng Server tụ họp đánh Boss (Boss Radar) khi bất kỳ cửa sổ nào phát hiện Boss.
// Hàm chính: ParseStateReport, ParseBossFoundReport, ParseCmdErrorReport, handleClientReport, SetAutoRallyBoss, RallyToLastBoss.
package socket

import (
	"errors"
	"fmt"
	"strconv"
	"strings"
	"time"
)

// SkhLootEvent mô tả sự kiện nhặt được đồ SKH / Sao từ cửa sổ game.
type SkhLootEvent struct {
	SessionID int    `json:"sessionId"`
	CharName  string `json:"charName"`
	SetName   string `json:"setName"`
	Stars     int    `json:"stars"`
	ItemName  string `json:"itemName"`
	Time      string `json:"time"`
}

// BossAlert lưu cảnh báo Boss mới nhất được phát hiện từ bất kỳ cửa sổ game nào.
type BossAlert struct {
	SessionID   int    `json:"sessionId"`
	CharName    string `json:"charName"`
	BossName    string `json:"bossName"`
	MapID       int    `json:"mapId"`
	MapName     string `json:"mapName"`
	ZoneID      int    `json:"zoneId"`
	ServerIndex int    `json:"serverIndex,omitempty"`
	FoundAt     string `json:"foundAt"`
}

// ParseStateReport đọc bản tin "STATE|char|mapId|mapName|zoneId|hp|maxHp|mp|maxMp|power|server|fps".
func ParseStateReport(line string) (SessionInfo, bool) {
	if !strings.HasPrefix(line, "STATE|") {
		return SessionInfo{}, false
	}
	parts := strings.Split(line, "|")
	if len(parts) < 12 {
		return SessionInfo{}, false
	}
	mapID, err1 := strconv.Atoi(parts[2])
	zoneID, err2 := strconv.Atoi(parts[4])
	if err1 != nil || err2 != nil {
		return SessionInfo{}, false
	}
	hp, _ := strconv.ParseInt(parts[5], 10, 64)
	maxHP, _ := strconv.ParseInt(parts[6], 10, 64)
	mp, _ := strconv.ParseInt(parts[7], 10, 64)
	maxMP, _ := strconv.ParseInt(parts[8], 10, 64)
	power, _ := strconv.ParseInt(parts[9], 10, 64)
	svNum, _ := strconv.Atoi(parts[10])
	fps, _ := strconv.Atoi(parts[11])
	accID := 0
	if len(parts) >= 13 {
		accID, _ = strconv.Atoi(strings.TrimSpace(parts[12]))
	}
	exitIP := ""
	if len(parts) >= 14 {
		exitIP = strings.TrimSpace(parts[13])
	}

	return SessionInfo{
		AccountID:   accID,
		ExitIP:      exitIP,
		CharName:    strings.TrimSpace(parts[1]),
		MapID:       mapID,
		MapName:     strings.TrimSpace(parts[3]),
		ZoneID:      zoneID,
		HP:          hp,
		MaxHP:       maxHP,
		MP:          mp,
		MaxMP:       maxMP,
		Power:       power,
		ServerIndex: svNum,
		FPS:         fps,
	}, true
}

// ParseBossFoundReport đọc bản tin "BOSS_FOUND|char|boss|mapId|mapName|zoneId".
func ParseBossFoundReport(sessionID int, line string) (BossAlert, bool) {
	if !strings.HasPrefix(line, "BOSS_FOUND|") {
		return BossAlert{}, false
	}
	parts := strings.Split(line, "|")
	if len(parts) < 6 {
		return BossAlert{}, false
	}
	mapID, err1 := strconv.Atoi(parts[3])
	zoneID, err2 := strconv.Atoi(parts[5])
	if err1 != nil || err2 != nil {
		return BossAlert{}, false
	}
	return BossAlert{
		SessionID: sessionID,
		CharName:  strings.TrimSpace(parts[1]),
		BossName:  strings.TrimSpace(parts[2]),
		MapID:     mapID,
		MapName:   strings.TrimSpace(parts[4]),
		ZoneID:    zoneID,
		FoundAt:   time.Now().Format("15:04:05"),
	}, true
}

// ParseCmdErrorReport đọc bản tin lỗi từ client: "CMD_ERR|<cmd>|<reason>" (hoặc "CMD_ERR|<reason>").
func ParseCmdErrorReport(line string) (string, string, bool) {
	if !strings.HasPrefix(line, "CMD_ERR|") {
		return "", "", false
	}
	parts := strings.SplitN(line, "|", 3)
	if len(parts) == 3 {
		cmd := strings.TrimSpace(parts[1])
		reason := strings.TrimSpace(parts[2])
		if cmd == "" && reason == "" {
			return "", "", false
		}
		if reason == "" {
			reason = "Lệnh không hợp lệ"
		}
		return cmd, reason, true
	}
	if len(parts) == 2 {
		reason := strings.TrimSpace(parts[1])
		if reason == "" {
			return "", "", false
		}
		return "", reason, true
	}
	return "", "", false
}

func (s *Server) handleClientReport(sessionID int, line string) {
	if strings.HasPrefix(line, "STATE|") {
		state, ok := ParseStateReport(line)
		if !ok {
			return
		}
		s.mu.RLock()
		sess := s.sessions[sessionID]
		s.mu.RUnlock()
		if sess == nil {
			return
		}
		majorChanged := sess.updateTelemetry(state)
		now := time.Now().UnixMilli()
		if majorChanged || now-s.lastStatePushMs.Load() >= 800 {
			s.lastStatePushMs.Store(now)
			s.notifyChange()
		}
		return
	}

	if strings.HasPrefix(line, "BOSS_FOUND|") {
		alert, ok := ParseBossFoundReport(sessionID, line)
		if !ok {
			return
		}
		s.mu.Lock()
		if sess := s.sessions[sessionID]; sess != nil {
			alert.ServerIndex = sess.info().ServerIndex
		}
		alertCopy := alert
		s.lastBoss = &alertCopy
		autoRally := s.autoRallyBoss
		s.mu.Unlock()

		s.logger.Info("boss", "[BOSS RADAR] #%d %s (SV %d) phát hiện BOSS [%s] tại %s (Map %d - K%d)",
			alert.SessionID, alert.CharName, alert.ServerIndex, alert.BossName, alert.MapName, alert.MapID, alert.ZoneID)
		if autoRally {
			rallied := s.RallyOthersToBoss(alert.SessionID, alert.MapID, alert.ZoneID, alert.ServerIndex, alert.CharName)
			if rallied > 0 {
				s.logger.Info("boss", "[AUTO RALLY] Đã gọi %d phiên cùng SV hội quân tới Map %d K%d (%s)",
					rallied, alert.MapID, alert.ZoneID, alert.CharName)
			}
		}
		s.notifyChange()
		return
	}

	if strings.HasPrefix(line, "SKH_STATE|") {
		parts := strings.Split(line, "|")
		if len(parts) < 7 {
			return
		}
		skhCnt, _ := strconv.Atoi(strings.TrimSpace(parts[3]))
		starCnt, _ := strconv.Atoi(strings.TrimSpace(parts[4]))
		luckPct, _ := strconv.Atoi(strings.TrimSpace(parts[6]))
		s.mu.RLock()
		sess := s.sessions[sessionID]
		s.mu.RUnlock()
		if sess != nil && sess.updateSkhTelemetry(
			strings.TrimSpace(parts[1]),
			strings.TrimSpace(parts[2]),
			skhCnt, starCnt,
			strings.TrimSpace(parts[5]),
			luckPct,
		) {
			s.notifyChange()
		}
		return
	}

	if strings.HasPrefix(line, "SKH_LOOT|") {
		parts := strings.Split(line, "|")
		if len(parts) < 5 {
			return
		}
		stars, _ := strconv.Atoi(strings.TrimSpace(parts[3]))
		ev := SkhLootEvent{
			SessionID: sessionID,
			CharName:  strings.TrimSpace(parts[1]),
			SetName:   strings.TrimSpace(parts[2]),
			Stars:     stars,
			ItemName:  strings.TrimSpace(parts[4]),
			Time:      time.Now().Format("15:04:05"),
		}
		s.logger.Info("upskh", "[#%d %s] Nhặt đồ quý: [%s %d★] %s", ev.SessionID, ev.CharName, ev.SetName, ev.Stars, ev.ItemName)
		s.mu.RLock()
		onLoot := s.onSkhLoot
		s.mu.RUnlock()
		if onLoot != nil {
			onLoot(ev)
		}
		return
	}

	if strings.HasPrefix(line, "CMD_ERR|") {
		cmd, reason, ok := ParseCmdErrorReport(line)
		if !ok {
			return
		}
		s.logger.Warn("socket", "[#%d] Lệnh báo lỗi (%s): %s", sessionID, cmd, reason)
		s.mu.RLock()
		onErr := s.onCommandError
		s.mu.RUnlock()
		if onErr != nil {
			onErr(sessionID, cmd, reason)
		}
	}
}

// SetAutoRallyBoss bật/tắt chế độ tự gọi toàn bộ phiên còn lại tụ họp khi bất kỳ phiên nào phát hiện Boss.
func (s *Server) SetAutoRallyBoss(enabled bool) ServerStatus {
	s.mu.Lock()
	s.autoRallyBoss = enabled
	s.mu.Unlock()
	s.logger.Info("boss", "Tự gọi hội quân khi thấy Boss: %v", enabled)
	s.notifyChange()
	return s.Status()
}

// RallyOthersToBoss gửi lệnh meetupboss tới mọi phiên khác cùng ServerIndex (nếu finderServer > 0).
func (s *Server) RallyOthersToBoss(finderSessionID, mapID, zoneID, finderServer int, finderName string) int {
	cmd := fmt.Sprintf("meetupboss %d %d", mapID, zoneID)
	if strings.TrimSpace(finderName) != "" {
		cmd = fmt.Sprintf("meetupboss %d %d %s", mapID, zoneID, strings.TrimSpace(finderName))
	}
	s.mu.RLock()
	targets := make([]*session, 0, len(s.sessions))
	for id, sess := range s.sessions {
		if id == finderSessionID {
			continue
		}
		if finderServer > 0 && sess.info().ServerIndex != finderServer {
			continue
		}
		targets = append(targets, sess)
	}
	s.mu.RUnlock()

	sent := 0
	for _, sess := range targets {
		if sess.enqueue(cmd) {
			sent++
		}
	}
	return sent
}

// RallyToLastBoss gọi toàn bộ phiên còn lại cùng Server hội quân tới Boss mới nhất mà Boss Radar vừa báo.
func (s *Server) RallyToLastBoss() (int, error) {
	s.mu.RLock()
	var alertCopy BossAlert
	hasAlert := s.lastBoss != nil
	if hasAlert {
		alertCopy = *s.lastBoss
	}
	s.mu.RUnlock()
	if !hasAlert {
		return 0, errors.New("chưa có cảnh báo Boss nào từ các cửa sổ game")
	}
	sent := s.RallyOthersToBoss(alertCopy.SessionID, alertCopy.MapID, alertCopy.ZoneID, alertCopy.ServerIndex, alertCopy.CharName)
	return sent, nil
}
