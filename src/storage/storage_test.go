// File storage_test.go kiểm thử toàn bộ thao tác SQLite (Users, SettingView, ResetIDs) bằng dữ liệu giả.
package storage

import (
	"path/filepath"
	"testing"
)

func openTestStore(t *testing.T) *Store {
	t.Helper()
	dbPath := filepath.Join(t.TempDir(), "Data", "app.data")
	store, err := Open(dbPath)
	if err != nil {
		t.Fatalf("Open thất bại: %v", err)
	}
	t.Cleanup(func() { _ = store.Close() })
	return store
}

func TestAccountsCRUDAndResetIDs(t *testing.T) {
	store := openTestStore(t)

	batch := []Account{
		{Username: "acc_test_1", Password: "enc_1", Server: 1, Note: "note1", Proxy: ""},
		{Username: "acc_test_2", Password: "enc_2", Server: 2, Note: "note2", Proxy: ""},
		{Username: "acc_test_3", Password: "enc_3", Server: 3, Note: "note3", Proxy: ""},
	}
	inserted, err := store.InsertAccountsBatch(batch)
	if err != nil {
		t.Fatalf("InsertAccountsBatch lỗi: %v", err)
	}
	if len(inserted) != 3 || inserted[2].ID != 3 {
		t.Fatalf("kết quả chèn sai: %+v", inserted)
	}

	if err := store.DeleteAccounts([]int{2}); err != nil {
		t.Fatalf("DeleteAccounts lỗi: %v", err)
	}
	if err := store.UpdateNoteBatch([]int{1, 3}, "da_doi_ghi_chu"); err != nil {
		t.Fatalf("UpdateNoteBatch lỗi: %v", err)
	}
	proxies := []string{"http:1.1.1.1:8080:u1:p1", "socks5:2.2.2.2:1080:u2:p2"}
	if err := store.UpdateProxyBatch([]int{1, 3}, proxies); err != nil {
		t.Fatalf("UpdateProxyBatch lỗi: %v", err)
	}

	if err := store.ResetAccountIDs(); err != nil {
		t.Fatalf("ResetAccountIDs lỗi: %v", err)
	}
	all, err := store.ListAccounts()
	if err != nil {
		t.Fatalf("ListAccounts lỗi: %v", err)
	}
	if len(all) != 2 || all[0].ID != 1 || all[1].ID != 2 {
		t.Fatalf("ID sau reset không liền mạch: %+v", all)
	}
	if all[0].Note != "da_doi_ghi_chu" || all[0].Proxy != proxies[0] || all[1].Proxy != proxies[1] {
		t.Fatalf("dữ liệu sau update không đúng: %+v", all)
	}
	if all[0].Password != "enc_1" || all[1].Password != "enc_3" {
		t.Fatalf("mật khẩu bị thay đổi ngoài ý muốn: %+v", all)
	}
}

func TestSettingsRoundTrip(t *testing.T) {
	store := openTestStore(t)

	cfg := DefaultSettings()
	cfg.HideUsername = true
	cfg.SizeClient = "800 x 450"
	cfg.FPS = "60"
	cfg.GraphicLevel = "2"
	cfg.LocalEnabled = true
	cfg.LocalAddr = "127.0.0.1:20188"
	cfg.NgrokEnabled = true
	cfg.NgrokAddr = "0.tcp.ap.ngrok.io:20188"
	cfg.ExeName = "ModX_VIP_"
	cfg.CaptchaAutoSolve = true
	cfg.CaptchaURL = "http://127.0.0.1:8000/api/solve-text"
	cfg.CaptchaAPIKey = "ab_0123456789abcdef0123456789abcdef"

	if err := store.SaveSettings(cfg); err != nil {
		t.Fatalf("SaveSettings lỗi: %v", err)
	}
	loaded, err := store.LoadSettings()
	if err != nil {
		t.Fatalf("LoadSettings lỗi: %v", err)
	}
	if loaded != cfg {
		t.Fatalf("cấu hình đọc lại không khớp:\ngot:  %+v\nwant: %+v", loaded, cfg)
	}
}

func TestLoadSettingsHandlesNullSettingValue(t *testing.T) {
	store := openTestStore(t)
	if _, err := store.db.Exec(`INSERT INTO SettingView (column_name, setting_value) VALUES ('fps', NULL)`); err != nil {
		t.Fatalf("chèn giá trị NULL lỗi: %v", err)
	}
	loaded, err := store.LoadSettings()
	if err != nil {
		t.Fatalf("LoadSettings phải chịu được setting_value NULL, nhận lỗi: %v", err)
	}
	if loaded.FPS != DefaultSettings().FPS {
		t.Fatalf("FPS mặc định sai khi setting_value NULL: got %q", loaded.FPS)
	}
}
