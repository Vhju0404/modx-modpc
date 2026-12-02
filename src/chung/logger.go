// File logger.go cung cấp bộ ghi nhật ký gọn nhẹ có ngữ cảnh và bộ đệm vòng cho giao diện.
// Hàm chính: NewLogger, Info, Warn, Error, Recent.
// Tuyệt đối không ghi mật khẩu, token hoặc chuỗi bí mật vào log.
package chung

import (
	"fmt"
	"log"
	"sync"
	"time"
)

const maxLogEntries = 200

// LogEntry biểu diễn một dòng nhật ký có thời gian, mức độ và thành phần.
type LogEntry struct {
	Time    string `json:"time"`
	Level   string `json:"level"`
	Scope   string `json:"scope"`
	Message string `json:"message"`
}

// Logger lưu nhật ký trong bộ nhớ và in ra stderr để tiện gỡ lỗi.
type Logger struct {
	mu      sync.RWMutex
	entries []LogEntry
}

// NewLogger khởi tạo logger mới với bộ đệm tối đa 200 dòng gần nhất.
func NewLogger() *Logger {
	return &Logger{
		entries: make([]LogEntry, 0, maxLogEntries),
	}
}

func (l *Logger) append(level, scope, format string, args ...any) {
	msg := fmt.Sprintf(format, args...)
	entry := LogEntry{
		Time:    time.Now().Format("15:04:05"),
		Level:   level,
		Scope:   scope,
		Message: msg,
	}

	log.Printf("[%s][%s] %s", level, scope, msg)

	l.mu.Lock()
	defer l.mu.Unlock()
	if len(l.entries) >= maxLogEntries {
		copy(l.entries, l.entries[1:])
		l.entries[len(l.entries)-1] = entry
		return
	}
	l.entries = append(l.entries, entry)
}

// Info ghi nhật ký thông tin hoạt động bình thường.
func (l *Logger) Info(scope, format string, args ...any) {
	l.append("INFO", scope, format, args...)
}

// Warn ghi nhật ký cảnh báo.
func (l *Logger) Warn(scope, format string, args ...any) {
	l.append("WARN", scope, format, args...)
}

// Error ghi nhật ký lỗi kèm ngữ cảnh.
func (l *Logger) Error(scope, format string, args ...any) {
	l.append("ERROR", scope, format, args...)
}

// Recent trả về bản sao danh sách nhật ký gần nhất.
func (l *Logger) Recent() []LogEntry {
	l.mu.RLock()
	defer l.mu.RUnlock()
	out := make([]LogEntry, len(l.entries))
	copy(out, l.entries)
	return out
}
