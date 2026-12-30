// File server.go quản lý TCP listener ControlManager, danh sách phiên game, heartbeat 1s
// và gửi lệnh hàng loạt / chỉ định 1 phiên.
// Hàm chính: NewServer, Start, Stop, Broadcast, SendTo, SendZoneCommand, Status.
package socket

import (
	"errors"
	"fmt"
	"net"
	"sort"
	"strconv"
	"strings"
	"sync"
	"sync/atomic"
	"time"

	"modx/hteam-modpc/src/chung"
)

const (
	heartbeatInterval     = time.Second
	maxConcurrentSessions = 200
)

// ServerStatus phản ánh trạng thái máy chủ Socket hiện tại cho giao diện.
type ServerStatus struct {
	Running       bool          `json:"running"`
	Address       string        `json:"address"`
	Port          int           `json:"port"`
	AllowLAN      bool          `json:"allowLan"`
	Count         int           `json:"count"`
	Sessions      []SessionInfo `json:"sessions"`
	AutoRallyBoss bool          `json:"autoRallyBoss"`
	LastBoss      *BossAlert    `json:"lastBoss,omitempty"`
}

// Server lắng nghe kết nối TCP từ các cửa sổ ModX_Game.exe và điều phối gửi lệnh.
type Server struct {
	mu              sync.RWMutex
	listener        net.Listener
	sessions        map[int]*session
	nextID          atomic.Int64
	lastBroadcastMs atomic.Int64
	lastStatePushMs atomic.Int64
	stopCh          chan struct{}
	running         bool
	port            int
	allowLAN        bool
	listenAddr      string
	autoRallyBoss   bool
	lastBoss        *BossAlert
	logger          *chung.Logger
	onChange        func(ServerStatus)
	onSessionClose  func(int)
	onCommandError  func(sessionID int, cmd, reason string)
	onSkhLoot       func(SkhLootEvent)
}

// NewServer khởi tạo máy chủ Socket chưa chạy.
func NewServer(logger *chung.Logger, onChange func(ServerStatus)) *Server {
	if logger == nil {
		logger = chung.NewLogger()
	}
	return &Server{
		sessions: make(map[int]*session),
		logger:   logger,
		onChange: onChange,
	}
}

// SetOnSessionClose đăng ký hàm gọi lại mỗi khi 1 phiên game ngắt kết nối (dùng dọn worker gắn theo session).
func (s *Server) SetOnSessionClose(fn func(int)) {
	s.mu.Lock()
	s.onSessionClose = fn
	s.mu.Unlock()
}

// SetOnCommandError đăng ký hàm gọi lại khi client game báo lỗi thực thi lệnh (CMD_ERR|...).
func (s *Server) SetOnCommandError(fn func(sessionID int, cmd, reason string)) {
	s.mu.Lock()
	s.onCommandError = fn
	s.mu.Unlock()
}

// SetOnSkhLoot đăng ký hàm gọi lại khi cửa sổ game nhặt được đồ SKH / Sao mới (SKH_LOOT|...).
func (s *Server) SetOnSkhLoot(fn func(SkhLootEvent)) {
	s.mu.Lock()
	s.onSkhLoot = fn
	s.mu.Unlock()
}

// Start mở cổng TCP lắng nghe (mặc định 127.0.0.1 để bảo mật, bật allowLAN sẽ nghe 0.0.0.0).
func (s *Server) Start(port int, allowLAN bool) error {
	if port < 0 || port > 65535 {
		return errors.New("cổng TCP phải nằm trong khoảng 1..65535")
	}

	s.mu.Lock()
	if s.running {
		s.mu.Unlock()
		return errors.New("máy chủ Socket đang chạy sẵn")
	}

	host := "127.0.0.1"
	if allowLAN {
		host = "0.0.0.0"
	}
	ln, err := net.Listen("tcp", fmt.Sprintf("%s:%d", host, port))
	if err != nil {
		s.mu.Unlock()
		return fmt.Errorf("không mở được cổng TCP %s:%d: %w", host, port, err)
	}

	actualPort := ln.Addr().(*net.TCPAddr).Port
	listenAddr := ln.Addr().String()
	stopCh := make(chan struct{})
	s.listener = ln
	s.port = actualPort
	s.allowLAN = allowLAN
	s.listenAddr = listenAddr
	s.stopCh = stopCh
	s.running = true
	s.lastBroadcastMs.Store(time.Now().UnixMilli())
	s.mu.Unlock()

	s.logger.Info("socket", "Máy chủ ControlManager đang nghe tại %s", listenAddr)
	go s.acceptLoop(ln)
	go s.heartbeatLoop(stopCh)
	s.notifyChange()
	return nil
}

// Stop dừng lắng nghe và ngắt toàn bộ phiên đang kết nối.
func (s *Server) Stop() error {
	s.mu.Lock()
	if !s.running {
		s.mu.Unlock()
		return nil
	}
	s.running = false
	ln := s.listener
	s.listener = nil
	close(s.stopCh)

	active := make([]*session, 0, len(s.sessions))
	for _, sess := range s.sessions {
		active = append(active, sess)
	}
	s.sessions = make(map[int]*session)
	onClose := s.onSessionClose
	s.mu.Unlock()

	if ln != nil {
		_ = ln.Close()
	}
	for _, sess := range active {
		sess.close()
		if onClose != nil {
			onClose(sess.id)
		}
	}
	s.logger.Info("socket", "Đã dừng máy chủ ControlManager")
	s.notifyChange()
	return nil
}

func (s *Server) acceptLoop(ln net.Listener) {
	for {
		conn, err := ln.Accept()
		if err != nil {
			return
		}
		id := int(s.nextID.Add(1))
		sess := newSession(id, conn, s.removeSession, s.handleClientReport)

		s.mu.Lock()
		if !s.running {
			s.mu.Unlock()
			_ = conn.Close()
			return
		}
		if len(s.sessions) >= maxConcurrentSessions {
			s.mu.Unlock()
			s.logger.Warn("socket", "Từ chối kết nối %s vì đã đạt giới hạn %d phiên", conn.RemoteAddr().String(), maxConcurrentSessions)
			_ = conn.Close()
			continue
		}
		s.sessions[id] = sess
		s.mu.Unlock()

		s.logger.Info("socket", "Nhận kết nối Session #%d từ %s", id, conn.RemoteAddr().String())
		sess.start()
		s.notifyChange()
	}
}

func (s *Server) removeSession(id int) {
	s.mu.Lock()
	_, existed := s.sessions[id]
	delete(s.sessions, id)
	onClose := s.onSessionClose
	s.mu.Unlock()

	if existed {
		s.logger.Info("socket", "Ngắt kết nối Session #%d", id)
		if onClose != nil {
			onClose(id)
		}
		s.notifyChange()
	}
}

func (s *Server) heartbeatLoop(stopCh <-chan struct{}) {
	ticker := time.NewTicker(heartbeatInterval)
	defer ticker.Stop()

	for {
		select {
		case <-stopCh:
			return
		case <-ticker.C:
			now := time.Now().UnixMilli()
			if now-s.lastBroadcastMs.Load() > 1000 && s.SessionCount() > 0 {
				s.Broadcast("Test Connect")
			}
		}
	}
}

// Broadcast gửi lệnh tới toàn bộ phiên đang kết nối.
func (s *Server) Broadcast(cmd string) int {
	cmd = strings.TrimSpace(cmd)
	if cmd == "" {
		return 0
	}

	s.mu.RLock()
	targets := make([]*session, 0, len(s.sessions))
	for _, sess := range s.sessions {
		targets = append(targets, sess)
	}
	s.mu.RUnlock()

	s.lastBroadcastMs.Store(time.Now().UnixMilli())
	sent := 0
	for _, sess := range targets {
		if sess.enqueue(cmd) {
			sent++
		}
	}
	return sent
}

// SendTo gửi lệnh tới 1 phiên cụ thể (nếu sessionID <= 0 thì gửi toàn bộ).
func (s *Server) SendTo(sessionID int, cmd string) error {
	cmd = strings.TrimSpace(cmd)
	if cmd == "" {
		return errors.New("lệnh gửi không được để trống")
	}
	if sessionID <= 0 {
		s.Broadcast(cmd)
		return nil
	}

	s.mu.RLock()
	sess, ok := s.sessions[sessionID]
	s.mu.RUnlock()
	if !ok {
		return fmt.Errorf("không tìm thấy Session #%d đang kết nối", sessionID)
	}
	if !sess.enqueue(cmd) {
		return fmt.Errorf("không gửi được lệnh tới Session #%d", sessionID)
	}
	return nil
}

// SendToAccount gửi lệnh trực tiếp tới mọi phiên game đang chạy của accountID (theo nrdId từ CLI).
func (s *Server) SendToAccount(accountID int, cmd string) int {
	cmd = strings.TrimSpace(cmd)
	if accountID <= 0 || cmd == "" {
		return 0
	}
	s.mu.RLock()
	var targets []*session
	for _, sess := range s.sessions {
		if sess.info().AccountID == accountID {
			targets = append(targets, sess)
		}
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

// SendZoneSearch gửi lệnh "swzone" (Vào vị trí) hoặc "nzone" (Đổi khu) tới toàn bộ phiên đang kết nối.
func (s *Server) SendZoneSearch(prefix, zonesText string) int {
	return s.SendZoneSearchTarget(0, prefix, zonesText)
}

// SendZoneSearchTarget gửi lệnh "swzone" hoặc "nzone" tới 1 phiên (sessionID > 0) hoặc toàn bộ (sessionID <= 0):
// "<prefix> <sessionCount> <zonesText> <csvSessionIDs>".
func (s *Server) SendZoneSearchTarget(sessionID int, prefix, zonesText string) int {
	cleanZones := strings.Join(strings.Fields(zonesText), "")
	if cleanZones == "" {
		return 0
	}
	if sessionID > 0 {
		s.mu.RLock()
		sess, ok := s.sessions[sessionID]
		s.mu.RUnlock()
		if !ok || sess == nil {
			return 0
		}
		cmd := fmt.Sprintf("%s 1 %s %d", prefix, cleanZones, sessionID)
		if sess.enqueue(cmd) {
			s.lastBroadcastMs.Store(time.Now().UnixMilli())
			return 1
		}
		return 0
	}

	s.mu.RLock()
	ids := make([]int, 0, len(s.sessions))
	for id := range s.sessions {
		ids = append(ids, id)
	}
	s.mu.RUnlock()
	if len(ids) == 0 {
		return 0
	}

	sort.Ints(ids)
	parts := make([]string, len(ids))
	for i, id := range ids {
		parts[i] = strconv.Itoa(id)
	}
	cmd := fmt.Sprintf("%s %d %s %s", prefix, len(ids), cleanZones, strings.Join(parts, ","))
	return s.Broadcast(cmd)
}

// SessionCount trả về số cửa sổ game đang kết nối.
func (s *Server) SessionCount() int {
	s.mu.RLock()
	defer s.mu.RUnlock()
	return len(s.sessions)
}

// Status trả về ảnh chụp đầy đủ trạng thái máy chủ và danh sách phiên sắp theo ID.
func (s *Server) Status() ServerStatus {
	s.mu.RLock()
	defer s.mu.RUnlock()

	list := make([]SessionInfo, 0, len(s.sessions))
	for _, sess := range s.sessions {
		list = append(list, sess.info())
	}
	sort.Slice(list, func(i, j int) bool { return list[i].ID < list[j].ID })

	var bossCopy *BossAlert
	if s.lastBoss != nil {
		b := *s.lastBoss
		bossCopy = &b
	}

	return ServerStatus{
		Running:       s.running,
		Address:       s.listenAddr,
		Port:          s.port,
		AllowLAN:      s.allowLAN,
		Count:         len(list),
		Sessions:      list,
		AutoRallyBoss: s.autoRallyBoss,
		LastBoss:      bossCopy,
	}
}

func (s *Server) notifyChange() {
	if s.onChange != nil {
		s.onChange(s.Status())
	}
}
