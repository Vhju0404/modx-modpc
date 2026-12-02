// File manager.go quản lý nhiều worker Auto Up SKH chạy song song theo từng Session ID.
// Hàm chính: NewManager, Start, Stop, StopAll, ListActive.
package upskh

import (
	"context"
	"sort"
	"sync"
	"time"

	"modx/hteam-modpc/src/chung"
)

// ActiveWorker mô tả 1 luồng Auto Up SKH đang chạy để hiển thị lên giao diện.
type ActiveWorker struct {
	SessionID int    `json:"sessionId"`
	MapID     int    `json:"mapId"`
	StartedAt string `json:"startedAt"`
	Config    Config `json:"config"`
}

type runningEntry struct {
	info   ActiveWorker
	cancel context.CancelFunc
}

// Manager điều phối bật/tắt các worker Up SKH an toàn đồng thời.
type Manager struct {
	mu       sync.Mutex
	sender   CommandSender
	logger   *chung.Logger
	workers  map[int]*runningEntry
	timings  workerTimings
	onChange func()
}

// NewManager tạo bộ quản lý Auto Up SKH gắn với CommandSender (máy chủ Socket).
func NewManager(sender CommandSender, logger *chung.Logger) *Manager {
	if logger == nil {
		logger = chung.NewLogger()
	}
	return &Manager{
		sender:  sender,
		logger:  logger,
		workers: make(map[int]*runningEntry),
		timings: defaultTimings(),
	}
}

// SetOnChange đăng ký hàm thông báo mỗi khi danh sách worker Auto Up SKH thay đổi.
func (m *Manager) SetOnChange(fn func()) {
	m.mu.Lock()
	m.onChange = fn
	m.mu.Unlock()
}

func (m *Manager) notifyChange() {
	m.mu.Lock()
	fn := m.onChange
	m.mu.Unlock()
	if fn != nil {
		fn()
	}
}

// Start khởi chạy (hoặc khởi động lại nếu đang chạy) Auto Up SKH cho 1 sessionID (0 = tất cả).
func (m *Manager) Start(cfg Config) ActiveWorker {
	if cfg.SessionID < 0 {
		cfg.SessionID = 0
	}
	normalizeIntervals(&cfg)
	cfg.MapID = ResolveMapID(cfg)

	m.mu.Lock()
	if existing, ok := m.workers[cfg.SessionID]; ok {
		existing.cancel()
		delete(m.workers, cfg.SessionID)
	}

	ctx, cancel := context.WithCancel(context.Background())
	entry := &runningEntry{
		info: ActiveWorker{
			SessionID: cfg.SessionID,
			MapID:     cfg.MapID,
			StartedAt: time.Now().Format("15:04:05"),
			Config:    cfg,
		},
		cancel: cancel,
	}
	m.workers[cfg.SessionID] = entry
	timings := m.timings
	m.mu.Unlock()

	m.logger.Info("upskh", "Bắt đầu Auto Up SKH cho Session #%d tại Map %d", cfg.SessionID, cfg.MapID)
	m.notifyChange()

	go runWorker(ctx, cfg, m.sender, timings, func() {
		removed := false
		m.mu.Lock()
		if cur, ok := m.workers[cfg.SessionID]; ok && cur == entry {
			delete(m.workers, cfg.SessionID)
			removed = true
		}
		m.mu.Unlock()
		if removed {
			m.notifyChange()
		}
	})
	return entry.info
}

// Stop dừng Auto Up SKH của 1 sessionID cụ thể.
func (m *Manager) Stop(sessionID int) bool {
	if sessionID < 0 {
		sessionID = 0
	}
	m.mu.Lock()
	entry, ok := m.workers[sessionID]
	if ok {
		entry.cancel()
		delete(m.workers, sessionID)
	}
	m.mu.Unlock()

	if ok {
		m.logger.Info("upskh", "Đã dừng Auto Up SKH cho Session #%d", sessionID)
		m.notifyChange()
	}
	return ok
}

// StopAll dừng toàn bộ worker Auto Up SKH đang hoạt động.
func (m *Manager) StopAll() {
	m.mu.Lock()
	hadAny := len(m.workers) > 0
	for id, entry := range m.workers {
		entry.cancel()
		delete(m.workers, id)
	}
	m.mu.Unlock()
	m.logger.Info("upskh", "Đã dừng toàn bộ luồng Auto Up SKH")
	if hadAny {
		m.notifyChange()
	}
}

// ListActive trả về danh sách các luồng Auto Up SKH đang chạy sắp theo Session ID.
func (m *Manager) ListActive() []ActiveWorker {
	m.mu.Lock()
	defer m.mu.Unlock()

	out := make([]ActiveWorker, 0, len(m.workers))
	for _, entry := range m.workers {
		out = append(out, entry.info)
	}
	sort.Slice(out, func(i, j int) bool { return out[i].SessionID < out[j].SessionID })
	return out
}
