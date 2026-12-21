// File service.go điều phối nghiệp vụ tài khoản giữa giao diện và lớp storage/crypto.
// Hàm chính: ListForDisplay, AddOne, ImportBulk, ChangePassword, ChangeNote, ChangeProxy, ClearProxy, Delete, DeleteAll, ResetIDs.
package account

import (
	"errors"
	"fmt"
	"strings"

	"modx/hteam-modpc/src/crypto"
	"modx/hteam-modpc/src/storage"
)

// DisplayAccount là dữ liệu tài khoản đã áp dụng tùy chọn ẩn tài khoản/proxy để hiện lên bảng.
type DisplayAccount struct {
	ID       int    `json:"id"`
	Username string `json:"username"`
	Server   int    `json:"server"`
	Proxy    string `json:"proxy"`
	Note     string `json:"note"`
}

// AddOneInput chứa dữ liệu thêm 1 tài khoản từ hộp thoại UI.
type AddOneInput struct {
	Username string `json:"username"`
	Password string `json:"password"`
	Server   int    `json:"server"`
	Note     string `json:"note"`
	Proxy    string `json:"proxy"`
}

// ImportBulkInput chứa dữ liệu nhập nhiều tài khoản từ hộp thoại UI.
type ImportBulkInput struct {
	RawText          string       `json:"rawText"`
	Format           ImportFormat `json:"format"`
	AlreadyEncrypted bool         `json:"alreadyEncrypted"`
}

// Service cung cấp các thao tác quản lý tài khoản sạch và an toàn.
type Service struct {
	store *storage.Store
}

// NewService tạo dịch vụ tài khoản gắn với Store SQLite.
func NewService(store *storage.Store) *Service {
	return &Service{store: store}
}

// ListForDisplay lấy danh sách tài khoản và tự che bằng dấu '*' nếu người dùng bật ẩn.
func (s *Service) ListForDisplay(hideUser, hideProxy bool) ([]DisplayAccount, error) {
	accounts, err := s.store.ListAccounts()
	if err != nil {
		return nil, err
	}

	out := make([]DisplayAccount, 0, len(accounts))
	for _, acc := range accounts {
		out = append(out, DisplayAccount{
			ID:       acc.ID,
			Username: maskIf(acc.Username, hideUser),
			Server:   acc.Server,
			Proxy:    maskIf(acc.Proxy, hideProxy),
			Note:     acc.Note,
		})
	}
	return out, nil
}

// AddOne kiểm tra dữ liệu, mã hóa mật khẩu 3DES và thêm 1 tài khoản vào CSDL.
func (s *Service) AddOne(in AddOneInput) (storage.Account, error) {
	username := strings.TrimSpace(in.Username)
	password := strings.TrimSpace(in.Password)
	if username == "" || (password == "" && !IsGuestUsername(username)) {
		return storage.Account{}, errors.New("tài khoản và mật khẩu không được để trống")
	}
	if strings.Contains(username, "|") || strings.Contains(password, "|") {
		return storage.Account{}, errors.New("tài khoản và mật khẩu không được chứa ký tự '|'")
	}
	if in.Server <= 0 {
		return storage.Account{}, errors.New("máy chủ phải lớn hơn 0")
	}
	proxy := strings.TrimSpace(in.Proxy)
	if proxy != "" {
		if err := ValidateProxyLine(proxy); err != nil {
			return storage.Account{}, err
		}
		proxy = NormalizeProxyLine(proxy)
	}

	encPass, err := crypto.EncryptPassword(password)
	if err != nil {
		return storage.Account{}, err
	}
	return s.store.InsertAccount(storage.Account{
		Username: username,
		Password: encPass,
		Server:   in.Server,
		Note:     strings.TrimSpace(in.Note),
		Proxy:    proxy,
	})
}

// ImportBulk phân tích nhiều dòng tài khoản, mã hóa mật khẩu (nếu chưa mã hóa) và chèn hàng loạt.
func (s *Service) ImportBulk(in ImportBulkInput) (int, error) {
	parsed, err := ParseBulkAccounts(in.RawText, in.Format)
	if err != nil {
		return 0, err
	}

	toInsert := make([]storage.Account, 0, len(parsed))
	for idx, item := range parsed {
		if strings.Contains(item.Username, "|") {
			return 0, fmt.Errorf("dòng %d (%s): tài khoản không được chứa ký tự '|'", idx+1, item.Username)
		}
		proxy := strings.TrimSpace(item.Proxy)
		if proxy != "" {
			if err := ValidateProxyLine(proxy); err != nil {
				return 0, fmt.Errorf("dòng %d (%s): %w", idx+1, item.Username, err)
			}
			proxy = NormalizeProxyLine(proxy)
		}
		storedPass := item.Password
		if !in.AlreadyEncrypted {
			if strings.Contains(item.Password, "|") {
				return 0, fmt.Errorf("dòng %d (%s): mật khẩu không được chứa ký tự '|'", idx+1, item.Username)
			}
			storedPass, err = crypto.EncryptPassword(item.Password)
			if err != nil {
				return 0, fmt.Errorf("mã hóa mật khẩu cho %s thất bại: %w", item.Username, err)
			}
		} else if storedPass == "" && IsGuestUsername(item.Username) {
			storedPass, err = crypto.EncryptPassword("")
			if err != nil {
				return 0, fmt.Errorf("mã hóa mật khẩu rỗng cho %s thất bại: %w", item.Username, err)
			}
		} else {
			decPass, decErr := crypto.DecryptPassword(storedPass)
			if decErr != nil {
				return 0, fmt.Errorf("dòng %d (%s): mật khẩu đã mã hóa không hợp lệ (3DES/Base64): %w", idx+1, item.Username, decErr)
			}
			if strings.Contains(decPass, "|") {
				return 0, fmt.Errorf("dòng %d (%s): mật khẩu giải mã không được chứa ký tự '|'", idx+1, item.Username)
			}
		}
		toInsert = append(toInsert, storage.Account{
			Username: item.Username,
			Password: storedPass,
			Server:   item.Server,
			Note:     item.Note,
			Proxy:    proxy,
		})
	}

	inserted, err := s.store.InsertAccountsBatch(toInsert)
	if err != nil {
		return 0, err
	}
	return len(inserted), nil
}

// ChangePassword đổi mật khẩu hàng loạt cho các ID đã chọn.
func (s *Service) ChangePassword(ids []int, newPass string, alreadyEncrypted bool) error {
	if len(ids) == 0 {
		return errors.New("chưa chọn tài khoản nào")
	}
	if strings.TrimSpace(newPass) == "" {
		return errors.New("mật khẩu mới không được để trống")
	}
	stored := newPass
	if !alreadyEncrypted {
		if strings.Contains(newPass, "|") {
			return errors.New("mật khẩu mới không được chứa ký tự '|'")
		}
		var err error
		stored, err = crypto.EncryptPassword(newPass)
		if err != nil {
			return err
		}
	} else {
		stored = strings.TrimSpace(newPass)
		decPass, err := crypto.DecryptPassword(stored)
		if err != nil {
			return fmt.Errorf("mật khẩu đã mã hóa không hợp lệ (3DES/Base64): %w", err)
		}
		if strings.Contains(decPass, "|") {
			return errors.New("mật khẩu giải mã không được chứa ký tự '|'")
		}
	}
	return s.store.UpdatePasswordBatch(ids, stored)
}

// ChangeNote đổi ghi chú hàng loạt cho các ID đã chọn.
func (s *Service) ChangeNote(ids []int, note string) error {
	if len(ids) == 0 {
		return errors.New("chưa chọn tài khoản nào")
	}
	return s.store.UpdateNoteBatch(ids, strings.TrimSpace(note))
}

// ChangeProxy kiểm tra và gán proxy xoay vòng cho các ID đã chọn.
func (s *Service) ChangeProxy(ids []int, rawProxyText string) error {
	if len(ids) == 0 {
		return errors.New("chưa chọn tài khoản nào")
	}
	proxies, err := ParseProxyLines(rawProxyText)
	if err != nil {
		return err
	}
	return s.store.UpdateProxyBatch(ids, proxies)
}

// ClearProxy xóa proxy của các ID đã chọn.
func (s *Service) ClearProxy(ids []int) error {
	if len(ids) == 0 {
		return errors.New("chưa chọn tài khoản nào")
	}
	return s.store.ClearProxyBatch(ids)
}

// Delete xóa các tài khoản theo danh sách ID.
func (s *Service) Delete(ids []int) error {
	if len(ids) == 0 {
		return errors.New("chưa chọn tài khoản nào")
	}
	return s.store.DeleteAccounts(ids)
}

// DeleteAll xóa toàn bộ tài khoản.
func (s *Service) DeleteAll() error {
	return s.store.DeleteAllAccounts()
}

// ResetIDs đánh lại số thứ tự ID liền mạch 1..N.
func (s *Service) ResetIDs() error {
	return s.store.ResetAccountIDs()
}

func maskIf(val string, hide bool) string {
	if !hide || val == "" {
		return val
	}
	return strings.Repeat("*", len([]rune(val)))
}
