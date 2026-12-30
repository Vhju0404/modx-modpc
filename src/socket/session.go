// Package socket triển khai máy chủ điều khiển TCP tương thích giao thức HEX của ModX_Game.exe.
// File session.go quản lý vòng đời 1 phiên kết nối TCP: hàng đợi gửi tuần tự, NoDelay và đóng sạch.
// Hàm chính: newSession, Start, Enqueue, Close, Info.
package socket

import (
	"bufio"
	"net"
	"strconv"
	"strings"
	"sync"
	"time"

	"modx/hteam-modpc/src/crypto"
)

const (
	sendQueueSize   = 256
	maxInboundBytes = 8192
)

// SessionInfo mô tả trạng thái 1 cửa sổ game đang kết nối vào ControlManager.
type SessionInfo struct {
	ID          int    `json:"id"`
	AccountID   int    `json:"accountId,omitempty"`
	ExitIP      string `json:"exitIp,omitempty"`
	RemoteAddr  string `json:"remoteAddr"`
	ConnectedAt string `json:"connectedAt"`
	CharName    string `json:"charName,omitempty"`
	MapID       int    `json:"mapId"`
	MapName     string `json:"mapName,omitempty"`
	ZoneID      int    `json:"zoneId"`
	HP          int64  `json:"hp,omitempty"`
	MaxHP       int64  `json:"maxHp,omitempty"`
	MP          int64  `json:"mp,omitempty"`
	MaxMP       int64  `json:"maxMp,omitempty"`
	Power       int64  `json:"power,omitempty"`
	ServerIndex int    `json:"serverIndex,omitempty"`
	FPS         int    `json:"fps,omitempty"`
	SkhState    string `json:"skhState,omitempty"`
	SkhStatus   string `json:"skhStatus,omitempty"`
	SkhCount    int    `json:"skhCount,omitempty"`
	StarCount   int    `json:"starCount,omitempty"`
	BoxSummary  string `json:"boxSummary,omitempty"`
	LuckPct     int    `json:"luckPct,omitempty"`
}

type session struct {
	id          int
	conn        net.Conn
	remoteAddr  string
	connectedAt time.Time
	sendCh      chan string
	done        chan struct{}
	closeOnce   sync.Once
	onClose     func(id int)
	onReport    func(id int, line string)
	stateMu     sync.RWMutex
	state       SessionInfo
}

func newSession(id int, conn net.Conn, onClose func(int), onReport func(int, string)) *session {
	if tcp, ok := conn.(*net.TCPConn); ok {
		_ = tcp.SetNoDelay(true)
	}
	return &session{
		id:          id,
		conn:        conn,
		remoteAddr:  conn.RemoteAddr().String(),
		connectedAt: time.Now(),
		sendCh:      make(chan string, sendQueueSize),
		done:        make(chan struct{}),
		onClose:     onClose,
		onReport:    onReport,
		state:       SessionInfo{MapID: -1, ZoneID: -1},
	}
}

func (s *session) start() {
	go s.writeLoop()
	go s.readLoop()
	s.enqueue("sessionID " + strconv.Itoa(s.id))
}

func (s *session) enqueue(cmd string) bool {
	select {
	case <-s.done:
		return false
	default:
	}
	select {
	case <-s.done:
		return false
	case s.sendCh <- cmd:
		return true
	default:
		s.close()
		return false
	}
}

func (s *session) writeLoop() {
	defer s.close()
	for {
		select {
		case <-s.done:
			return
		case cmd := <-s.sendCh:
			payload := []byte(crypto.EncodeUTF8Hex(cmd) + "\n")
			_ = s.conn.SetWriteDeadline(time.Now().Add(5 * time.Second))
			if _, err := s.conn.Write(payload); err != nil {
				return
			}
		}
	}
}

func (s *session) readLoop() {
	defer s.close()
	scanner := bufio.NewScanner(s.conn)
	scanner.Buffer(make([]byte, 1024), maxInboundBytes)
	for scanner.Scan() {
		raw := strings.TrimSpace(scanner.Text())
		if raw == "" || s.onReport == nil {
			continue
		}
		decoded, err := crypto.DecodeUTF8Hex(raw)
		if err != nil || strings.TrimSpace(decoded) == "" {
			continue
		}
		s.onReport(s.id, strings.TrimSpace(decoded))
	}
}

func (s *session) updateTelemetry(next SessionInfo) bool {
	s.stateMu.Lock()
	major := s.state.CharName != next.CharName || s.state.MapID != next.MapID || s.state.ZoneID != next.ZoneID ||
		s.state.AccountID != next.AccountID || s.state.ExitIP != next.ExitIP
	// Giữ lại telemetry SKH khi nhận STATE định kỳ
	next.SkhState = s.state.SkhState
	next.SkhStatus = s.state.SkhStatus
	next.SkhCount = s.state.SkhCount
	next.StarCount = s.state.StarCount
	next.BoxSummary = s.state.BoxSummary
	next.LuckPct = s.state.LuckPct
	s.state = next
	s.stateMu.Unlock()
	return major
}

func (s *session) updateSkhTelemetry(skhState, skhStatus string, skhCount, starCount int, boxSummary string, luckPct int) bool {
	s.stateMu.Lock()
	changed := s.state.SkhState != skhState || s.state.SkhStatus != skhStatus ||
		s.state.SkhCount != skhCount || s.state.StarCount != starCount || s.state.BoxSummary != boxSummary || s.state.LuckPct != luckPct
	s.state.SkhState = skhState
	s.state.SkhStatus = skhStatus
	s.state.SkhCount = skhCount
	s.state.StarCount = starCount
	s.state.BoxSummary = boxSummary
	s.state.LuckPct = luckPct
	s.stateMu.Unlock()
	return changed
}

func (s *session) close() {
	s.closeOnce.Do(func() {
		close(s.done)
		_ = s.conn.Close()
		if s.onClose != nil {
			s.onClose(s.id)
		}
	})
}

func (s *session) info() SessionInfo {
	s.stateMu.RLock()
	st := s.state
	s.stateMu.RUnlock()
	st.ID = s.id
	st.RemoteAddr = s.remoteAddr
	st.ConnectedAt = s.connectedAt.Format("15:04:05")
	return st
}
