// File manager.go quản lý nhiều worker Auto Up SKH chạy song song theo từng Session ID.
// Hàm chính: NewManager, Start, Stop, StopAll, ListActive.
package upskh

import (
	"context"
	"errors"
	"fmt"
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
	mu          sync.Mutex
	sender      CommandSender
	stateReader StateReader
	logger      *chung.Logger
	workers     map[int]*runningEntry
	timings     workerTimings
	onChange    func()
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

// SetStateReader gắn nguồn đọc trạng thái phiên game để vòng lặp Up SKH chạy theo state thực tế.
func (m *Manager) SetStateReader(reader StateReader) {
	m.mu.Lock()
	m.stateReader = reader
	m.mu.Unlock()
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
// Chặn chạy song song worker 0 (tất cả) với worker riêng lẻ (k > 0) để tránh trùng lệnh.
func (m *Manager) Start(cfg Config) (ActiveWorker, error) {
	if cfg.SessionID < 0 {
		cfg.SessionID = 0
	}
	normalizeIntervals(&cfg)
	cfg.MapID = ResolveMapID(cfg)

	m.mu.Lock()
	if cfg.SessionID == 0 {
		conflictID := 0
		for id := range m.workers {
			if id > 0 && (conflictID == 0 || id < conflictID) {
				conflictID = id
			}
		}
		if conflictID > 0 {
			m.mu.Unlock()
			return ActiveWorker{}, fmt.Errorf("đang có luồng Auto Up SKH riêng cho Session #%d; vui lòng dừng trước khi bật cho tất cả", conflictID)
		}
	} else if _, hasAll := m.workers[0]; hasAll {
		m.mu.Unlock()
		return ActiveWorker{}, errors.New("đang chạy Auto Up SKH cho tất cả Session (#0); vui lòng dừng trước khi bật riêng lẻ")
	}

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
	reader := m.stateReader
	m.mu.Unlock()

	m.logger.Info("upskh", "Bắt đầu Auto Up SKH cho Session #%d tại Map %d", cfg.SessionID, cfg.MapID)
	m.notifyChange()

	go runWorker(ctx, cfg, m.sender, reader, timings, func() {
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
	return entry.info, nil
}

// Stop dừng Auto Up SKH của 1 sessionID cụ thể và gửi tansat_off để client ngừng đánh.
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
	sender := m.sender
	m.mu.Unlock()

	if ok {
		if sender != nil {
			if entry.info.Config.UseClientEngine {
				_ = sender.SendTo(sessionID, CmdSkhStop)
			}
			_ = sender.SendTo(sessionID, CmdTanSatOff)
		}
		m.logger.Info("upskh", "Đã dừng Auto Up SKH cho Session #%d", sessionID)
		m.notifyChange()
	}
	return ok
}

// StopAll dừng toàn bộ worker Auto Up SKH đang hoạt động và gửi tansat_off.
func (m *Manager) StopAll() {
	m.mu.Lock()
	stopped := make([]ActiveWorker, 0, len(m.workers))
	for id, entry := range m.workers {
		entry.cancel()
		delete(m.workers, id)
		stopped = append(stopped, entry.info)
	}
	sender := m.sender
	m.mu.Unlock()

	sort.Slice(stopped, func(i, j int) bool { return stopped[i].SessionID < stopped[j].SessionID })
	if sender != nil {
		for _, w := range stopped {
			if w.Config.UseClientEngine {
				_ = sender.SendTo(w.SessionID, CmdSkhStop)
			}
			_ = sender.SendTo(w.SessionID, CmdTanSatOff)
		}
	}
	m.logger.Info("upskh", "Đã dừng toàn bộ luồng Auto Up SKH")
	if len(stopped) > 0 {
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
