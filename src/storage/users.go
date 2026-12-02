// File users.go thực hiện toàn bộ thao tác CRUD và sắp xếp lại ID trên bảng Users.
// Hàm chính: ListAccounts, InsertAccount, InsertAccountsBatch, DeleteAccounts,
// UpdatePasswordBatch, UpdateNoteBatch, UpdateProxyBatch, ClearProxyBatch, ResetAccountIDs.
package storage

import (
	"database/sql"
	"errors"
	"fmt"
	"strings"
)

// Account ánh xạ trực tiếp 1 dòng trong bảng Users của Data\app.data.
type Account struct {
	ID       int    `json:"id"`
	Username string `json:"username"`
	Password string `json:"-"` // Không xuất mật khẩu mã hóa trực tiếp ra JSON giao diện
	Server   int    `json:"server"`
	Note     string `json:"note"`
	Proxy    string `json:"proxy"`
}

func scanAccount(scanner interface{ Scan(...any) error }) (Account, error) {
	var (
		acc   Account
		note  sql.NullString
		proxy sql.NullString
	)
	err := scanner.Scan(&acc.ID, &acc.Username, &acc.Password, &acc.Server, &note, &proxy)
	if err != nil {
		return Account{}, err
	}
	acc.Note = note.String
	acc.Proxy = proxy.String
	return acc, nil
}

// ListAccounts trả về toàn bộ danh sách tài khoản theo thứ tự ID tăng dần.
func (s *Store) ListAccounts() ([]Account, error) {
	rows, err := s.db.Query(`SELECT id, username, password, server, note, proxy FROM Users ORDER BY id ASC`)
	if err != nil {
		return nil, fmt.Errorf("truy vấn danh sách tài khoản thất bại: %w", err)
	}
	defer rows.Close()

	var result []Account
	for rows.Next() {
		acc, err := scanAccount(rows)
		if err != nil {
			return nil, fmt.Errorf("đọc dòng tài khoản thất bại: %w", err)
		}
		result = append(result, acc)
	}
	return result, rows.Err()
}

// GetAccountsByIDs lấy danh sách tài khoản khớp theo các ID yêu cầu (giữ thứ tự ID tăng dần).
func (s *Store) GetAccountsByIDs(ids []int) ([]Account, error) {
	if len(ids) == 0 {
		return nil, nil
	}
	placeholders := make([]string, len(ids))
	args := make([]any, len(ids))
	for i, id := range ids {
		placeholders[i] = "?"
		args[i] = id
	}

	query := fmt.Sprintf(
		`SELECT id, username, password, server, note, proxy FROM Users WHERE id IN (%s) ORDER BY id ASC`,
		strings.Join(placeholders, ","),
	)
	rows, err := s.db.Query(query, args...)
	if err != nil {
		return nil, fmt.Errorf("truy vấn tài khoản theo ID thất bại: %w", err)
	}
	defer rows.Close()

	var result []Account
	for rows.Next() {
		acc, err := scanAccount(rows)
		if err != nil {
			return nil, err
		}
		result = append(result, acc)
	}
	return result, rows.Err()
}

// GetAccountsByRange lấy các tài khoản có ID nằm trong đoạn [fromID, toID].
func (s *Store) GetAccountsByRange(fromID, toID int) ([]Account, error) {
	if fromID <= 0 || toID <= 0 || fromID > toID {
		return nil, errors.New("khoảng ID không hợp lệ (cần 0 < từ ID <= đến ID)")
	}
	rows, err := s.db.Query(
		`SELECT id, username, password, server, note, proxy FROM Users WHERE id >= ? AND id <= ? ORDER BY id ASC`,
		fromID, toID,
	)
	if err != nil {
		return nil, fmt.Errorf("truy vấn khoảng tài khoản thất bại: %w", err)
	}
	defer rows.Close()

	var result []Account
	for rows.Next() {
		acc, err := scanAccount(rows)
		if err != nil {
			return nil, err
		}
		result = append(result, acc)
	}
	return result, rows.Err()
}

// InsertAccount thêm 1 tài khoản (mật khẩu đã được mã hóa 3DES sẵn) và trả về bản ghi có ID mới.
func (s *Store) InsertAccount(acc Account) (Account, error) {
	res, err := s.db.Exec(
		`INSERT INTO Users (username, password, server, note, proxy) VALUES (?, ?, ?, ?, ?)`,
		acc.Username, acc.Password, acc.Server, acc.Note, acc.Proxy,
	)
	if err != nil {
		return Account{}, fmt.Errorf("thêm tài khoản thất bại: %w", err)
	}
	id, err := res.LastInsertId()
	if err != nil {
		return Account{}, err
	}
	acc.ID = int(id)
	return acc, nil
}

// InsertAccountsBatch thêm nhiều tài khoản trong 1 giao dịch để nhanh và đảm bảo toàn vẹn.
func (s *Store) InsertAccountsBatch(accounts []Account) ([]Account, error) {
	if len(accounts) == 0 {
		return nil, nil
	}
	tx, err := s.db.Begin()
	if err != nil {
		return nil, err
	}
	defer func() { _ = tx.Rollback() }()

	stmt, err := tx.Prepare(`INSERT INTO Users (username, password, server, note, proxy) VALUES (?, ?, ?, ?, ?)`)
	if err != nil {
		return nil, err
	}
	defer stmt.Close()

	inserted := make([]Account, 0, len(accounts))
	for _, acc := range accounts {
		res, err := stmt.Exec(acc.Username, acc.Password, acc.Server, acc.Note, acc.Proxy)
		if err != nil {
			return nil, fmt.Errorf("lỗi khi chèn tài khoản %s: %w", acc.Username, err)
		}
		id, err := res.LastInsertId()
		if err != nil {
			return nil, err
		}
		acc.ID = int(id)
		inserted = append(inserted, acc)
	}

	if err := tx.Commit(); err != nil {
		return nil, err
	}
	return inserted, nil
}

// DeleteAccounts xóa danh sách tài khoản theo ID trong 1 giao dịch.
func (s *Store) DeleteAccounts(ids []int) error {
	if len(ids) == 0 {
		return nil
	}
	return s.execInTx(`DELETE FROM Users WHERE id = ?`, func(stmt *sql.Stmt) error {
		for _, id := range ids {
			if _, err := stmt.Exec(id); err != nil {
				return err
			}
		}
		return nil
	})
}

// DeleteAllAccounts xóa toàn bộ tài khoản trong bảng Users.
func (s *Store) DeleteAllAccounts() error {
	_, err := s.db.Exec(`DELETE FROM Users`)
	return err
}

// UpdatePasswordBatch cập nhật mật khẩu (đã mã hóa 3DES) cho các tài khoản chọn.
func (s *Store) UpdatePasswordBatch(ids []int, encryptedPassword string) error {
	return s.execInTx(`UPDATE Users SET password = ? WHERE id = ?`, func(stmt *sql.Stmt) error {
		for _, id := range ids {
			if _, err := stmt.Exec(encryptedPassword, id); err != nil {
				return err
			}
		}
		return nil
	})
}

// UpdateNoteBatch cập nhật ghi chú cho các tài khoản chọn.
func (s *Store) UpdateNoteBatch(ids []int, note string) error {
	return s.execInTx(`UPDATE Users SET note = ? WHERE id = ?`, func(stmt *sql.Stmt) error {
		for _, id := range ids {
			if _, err := stmt.Exec(note, id); err != nil {
				return err
			}
		}
		return nil
	})
}

// UpdateProxyBatch gán danh sách proxy xoay vòng (round-robin) cho các tài khoản chọn.
func (s *Store) UpdateProxyBatch(ids []int, proxies []string) error {
	if len(proxies) == 0 {
		return errors.New("danh sách proxy không được để trống")
	}
	return s.execInTx(`UPDATE Users SET proxy = ? WHERE id = ?`, func(stmt *sql.Stmt) error {
		for i, id := range ids {
			proxy := proxies[i%len(proxies)]
			if _, err := stmt.Exec(proxy, id); err != nil {
				return err
			}
		}
		return nil
	})
}

// ClearProxyBatch xóa sạch proxy của các tài khoản chọn.
func (s *Store) ClearProxyBatch(ids []int) error {
	return s.execInTx(`UPDATE Users SET proxy = '' WHERE id = ?`, func(stmt *sql.Stmt) error {
		for _, id := range ids {
			if _, err := stmt.Exec(id); err != nil {
				return err
			}
		}
		return nil
	})
}

// ResetAccountIDs đánh lại số thứ tự ID liền mạch 1..N tương thích tuyệt đối bản C#.
func (s *Store) ResetAccountIDs() error {
	tx, err := s.db.Begin()
	if err != nil {
		return err
	}
	defer func() { _ = tx.Rollback() }()

	queries := []string{
		`DROP TABLE IF EXISTS Users_Backup;`,
		`CREATE TABLE Users_Backup (
			id INTEGER PRIMARY KEY AUTOINCREMENT,
			username TEXT NOT NULL,
			password TEXT NOT NULL,
			server INTEGER NOT NULL,
			note TEXT,
			proxy TEXT
		);`,
		`INSERT INTO Users_Backup (username, password, server, note, proxy)
		 SELECT username, password, server, note, proxy FROM Users ORDER BY id ASC;`,
		`DROP TABLE Users;`,
		`ALTER TABLE Users_Backup RENAME TO Users;`,
		`UPDATE sqlite_sequence SET seq = (SELECT IFNULL(MAX(id), 0) FROM Users) WHERE name = 'Users';`,
	}

	for _, q := range queries {
		if _, err := tx.Exec(q); err != nil {
			return fmt.Errorf("sắp xếp lại số thứ tự thất bại: %w", err)
		}
	}
	return tx.Commit()
}

func (s *Store) execInTx(query string, run func(*sql.Stmt) error) error {
	tx, err := s.db.Begin()
	if err != nil {
		return err
	}
	defer func() { _ = tx.Rollback() }()

	stmt, err := tx.Prepare(query)
	if err != nil {
		return err
	}
	defer stmt.Close()

	if err := run(stmt); err != nil {
		return err
	}
	return tx.Commit()
}
