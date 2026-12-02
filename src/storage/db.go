// Package storage quản lý CSDL SQLite thuần Go (modernc.org/sqlite) cho Data\app.data.
// File db.go khởi tạo kết nối, bật chế độ WAL và đảm bảo đủ 2 bảng Users & SettingView.
// Hàm chính: Open, Close.
package storage

import (
	"database/sql"
	"fmt"
	"os"
	"path/filepath"

	_ "modernc.org/sqlite"
)

// Store bao bọc kết nối SQLite an toàn đồng thời cho một tệp app.data.
type Store struct {
	db   *sql.DB
	path string
}

// Open mở (hoặc tạo mới) tệp CSDL SQLite, bật WAL và tạo các bảng chuẩn nếu chưa có.
func Open(dbPath string) (*Store, error) {
	if err := os.MkdirAll(filepath.Dir(dbPath), 0o755); err != nil {
		return nil, fmt.Errorf("không tạo được thư mục chứa CSDL: %w", err)
	}

	db, err := sql.Open("sqlite", dbPath)
	if err != nil {
		return nil, fmt.Errorf("không mở được SQLite %s: %w", dbPath, err)
	}
	db.SetMaxOpenConns(1)

	store := &Store{db: db, path: dbPath}
	if err := store.initSchema(); err != nil {
		_ = db.Close()
		return nil, err
	}
	return store, nil
}

func (s *Store) initSchema() error {
	stmts := []string{
		`PRAGMA journal_mode = WAL;`,
		`PRAGMA synchronous = NORMAL;`,
		`PRAGMA busy_timeout = 5000;`,
		`CREATE TABLE IF NOT EXISTS Users (
			id INTEGER PRIMARY KEY AUTOINCREMENT,
			username TEXT NOT NULL,
			password TEXT NOT NULL,
			server INTEGER NOT NULL,
			note TEXT,
			proxy TEXT
		);`,
		`CREATE TABLE IF NOT EXISTS SettingView (
			column_name TEXT PRIMARY KEY,
			setting_value TEXT
		);`,
	}

	for _, stmt := range stmts {
		if _, err := s.db.Exec(stmt); err != nil {
			return fmt.Errorf("khởi tạo lược đồ SQLite thất bại: %w", err)
		}
	}
	return nil
}

// Close đóng kết nối CSDL an toàn.
func (s *Store) Close() error {
	if s == nil || s.db == nil {
		return nil
	}
	return s.db.Close()
}

// Path trả về đường dẫn tệp CSDL đang mở.
func (s *Store) Path() string {
	return s.path
}
