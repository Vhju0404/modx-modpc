// File account_test.go kiểm thử đủ 8 định dạng nhập tài khoản, kiểm định Proxy và nghiệp vụ Service.
package account

import (
	"path/filepath"
	"testing"

	"modx/hteam-modpc/src/crypto"
	"modx/hteam-modpc/src/storage"
)

func TestParseAllStandardFormats(t *testing.T) {
	cases := []struct {
		name      string
		format    ImportFormat
		line      string
		wantUser  string
		wantPass  string
		wantSv    int
		wantNote  string
		wantProxy string
	}{
		{"1_stt_tk_sv_mk", FormatSttTkSvMk, "1|user1|2|pass1", "user1", "pass1", 2, "", ""},
		{"2_tk_sv_mk", FormatTkSvMk, "user2|3|pass2", "user2", "pass2", 3, "", ""},
		{"3_stt_tk_sv_mk_note", FormatSttTkSvMkNote, "1|user3|4|pass3|ghi chu", "user3", "pass3", 4, "ghi chu", ""},
		{"4_tk_sv_mk_note", FormatTkSvMkNote, "user4|5|pass4|note4", "user4", "pass4", 5, "note4", ""},
		{"5_stt_full", FormatSttTkSvMkNoteProxy, "1|user5|6|pass5|n5|http:1.1.1.1:80:u:p", "user5", "pass5", 6, "n5", "http:1.1.1.1:80:u:p"},
		{"6_full", FormatTkSvMkNoteProxy, "user6|7|pass6|n6|socks5:2.2.2.2:1080:u:p", "user6", "pass6", 7, "n6", "socks5:2.2.2.2:1080:u:p"},
		{"7_stt_proxy", FormatSttTkSvMkProxy, "1|user7|8|pass7|http:3.3.3.3:8080:u:p", "user7", "pass7", 8, "", "http:3.3.3.3:8080:u:p"},
		{"8_proxy", FormatTkSvMkProxy, "user8|9|pass8|http:4.4.4.4:8080:u:p", "user8", "pass8", 9, "", "http:4.4.4.4:8080:u:p"},
	}

	for _, tc := range cases {
		t.Run(tc.name, func(t *testing.T) {
			list, err := ParseBulkAccounts(tc.line, tc.format)
			if err != nil {
				t.Fatalf("ParseBulkAccounts lỗi: %v", err)
			}
			if len(list) != 1 {
				t.Fatalf("cần 1 tài khoản, nhận %d", len(list))
			}
			got := list[0]
			if got.Username != tc.wantUser || got.Password != tc.wantPass ||
				got.Server != tc.wantSv || got.Note != tc.wantNote || got.Proxy != tc.wantProxy {
				t.Fatalf("kết quả sai: %+v", got)
			}
		})
	}
}

func TestValidateProxy(t *testing.T) {
	if err := ValidateProxyLine("http:127.0.0.1:8080:user:pass"); err != nil {
		t.Fatalf("proxy http hợp lệ bị báo lỗi: %v", err)
	}
	if err := ValidateProxyLine("socks5:10.0.0.1:1080:user:pass"); err != nil {
		t.Fatalf("proxy socks5 hợp lệ bị báo lỗi: %v", err)
	}
	badCases := []string{
		"",
		"ftp:1.1.1.1:21:u:p",
		"http:1.1.1.1:80",
		"http::80:u:p",
		"http:127.0.0.1:not_a_port:u:p",
		"http:127.0.0.1:0:u:p",
		"socks5:127.0.0.1:65536:u:p",
		"http:127.0.0.1 :8080:u:p",
	}
	for _, bad := range badCases {
		if err := ValidateProxyLine(bad); err == nil {
			t.Fatalf("kỳ vọng lỗi với proxy sai %q", bad)
		}
	}
}

func TestImportBulkRejectsBadProxyAndBadCipher(t *testing.T) {
	store, err := storage.Open(filepath.Join(t.TempDir(), "Data", "app.data"))
	if err != nil {
		t.Fatalf("mở store lỗi: %v", err)
	}
	defer store.Close()

	svc := NewService(store)
	if _, err := svc.ImportBulk(ImportBulkInput{
		RawText: "u1|1|p1|http:1.1.1.1:badport:u:p",
		Format:  FormatTkSvMkProxy,
	}); err == nil {
		t.Fatal("ImportBulk phải từ chối dòng có Proxy port không hợp lệ")
	}
	if _, err := svc.ImportBulk(ImportBulkInput{
		RawText:          "u2|1|NOT_VALID_BASE64!!!",
		Format:           FormatTkSvMk,
		AlreadyEncrypted: true,
	}); err == nil {
		t.Fatal("ImportBulk phải từ chối mật khẩu đã mã hóa sai Base64/3DES")
	}
}

func TestServiceMaskingAndBatchOperations(t *testing.T) {
	store, err := storage.Open(filepath.Join(t.TempDir(), "Data", "app.data"))
	if err != nil {
		t.Fatalf("mở store lỗi: %v", err)
	}
	defer store.Close()

	svc := NewService(store)
	count, err := svc.ImportBulk(ImportBulkInput{
		RawText: "demo_acc_1|1|demo_pass_1\ndemo_acc_2|2|demo_pass_2",
		Format:  FormatTkSvMk,
	})
	if err != nil || count != 2 {
		t.Fatalf("ImportBulk thất bại: count=%d err=%v", count, err)
	}

	if err := svc.ChangeProxy([]int{1, 2}, "http:1.1.1.1:80:u:p"); err != nil {
		t.Fatalf("ChangeProxy lỗi: %v", err)
	}

	masked, err := svc.ListForDisplay(true, true)
	if err != nil {
		t.Fatalf("ListForDisplay lỗi: %v", err)
	}
	if masked[0].Username != "**********" || masked[0].Proxy != "*******************" {
		t.Fatalf("che thông tin sai: %+v", masked[0])
	}

	if err := svc.ChangePassword([]int{1}, "  yAlxXavLgpA=\r\n", true); err != nil {
		t.Fatalf("ChangePassword với cipher có khoảng trắng thừa phải hợp lệ: %v", err)
	}
}

func TestServiceNormalizesProxyAndRejectsPipeInCredentials(t *testing.T) {
	store, err := storage.Open(filepath.Join(t.TempDir(), "Data", "app.data"))
	if err != nil {
		t.Fatalf("mở store lỗi: %v", err)
	}
	defer store.Close()

	svc := NewService(store)

	// Chặn ký tự '|' trong username và password khi thêm 1 TK.
	if _, err := svc.AddOne(AddOneInput{Username: "bad|user", Password: "ok", Server: 1}); err == nil {
		t.Fatal("AddOne phải từ chối username chứa '|'")
	}
	if _, err := svc.AddOne(AddOneInput{Username: "okuser", Password: "bad|pass", Server: 1}); err == nil {
		t.Fatal("AddOne phải từ chối password chứa '|'")
	}

	// Chuẩn hóa scheme Proxy viết HOA về chữ thường, giữ nguyên hoa/thường User/Pass.
	added, err := svc.AddOne(AddOneInput{
		Username: "okuser",
		Password: "okpass",
		Server:   1,
		Proxy:    "HTTP:10.0.0.1:8080:MyUser:MyPass",
	})
	if err != nil {
		t.Fatalf("AddOne hợp lệ báo lỗi: %v", err)
	}
	if added.Proxy != "http:10.0.0.1:8080:MyUser:MyPass" {
		t.Fatalf("AddOne không chuẩn hóa scheme proxy về chữ thường: got=%q", added.Proxy)
	}

	// ImportBulk & ChangeProxy cũng phải chuẩn hóa scheme SOCKS5 -> socks5.
	n, err := svc.ImportBulk(ImportBulkInput{
		RawText: "u2|2|p2|SOCKS5:10.0.0.2:1080:User2:Pass2",
		Format:  FormatTkSvMkProxy,
	})
	if err != nil || n != 1 {
		t.Fatalf("ImportBulk proxy viết hoa lỗi: n=%d err=%v", n, err)
	}
	if err := svc.ChangeProxy([]int{added.ID}, "SOCKS5:10.0.0.3:1080:U3:P3"); err != nil {
		t.Fatalf("ChangeProxy lỗi: %v", err)
	}
	list, err := svc.ListForDisplay(false, false)
	if err != nil || len(list) != 2 {
		t.Fatalf("ListForDisplay lỗi: %+v err=%v", list, err)
	}
	if list[0].Proxy != "socks5:10.0.0.3:1080:U3:P3" || list[1].Proxy != "socks5:10.0.0.2:1080:User2:Pass2" {
		t.Fatalf("scheme proxy chưa được chuẩn hóa lowercase: %+v", list)
	}

	// Chặn ký tự '|' khi đổi mật khẩu (cả plaintext lẫn ciphertext giải mã ra có '|').
	if err := svc.ChangePassword([]int{added.ID}, "new|pass", false); err == nil {
		t.Fatal("ChangePassword phải từ chối mật khẩu mới chứa '|'")
	}
	badEnc, err := crypto.EncryptPassword("enc|pipe")
	if err != nil {
		t.Fatalf("EncryptPassword lỗi: %v", err)
	}
	if err := svc.ChangePassword([]int{added.ID}, badEnc, true); err == nil {
		t.Fatal("ChangePassword(alreadyEncrypted) phải từ chối mật khẩu giải mã chứa '|'")
	}
	if _, err := svc.ImportBulk(ImportBulkInput{
		RawText:          "u3|1|" + badEnc,
		Format:           FormatTkSvMk,
		AlreadyEncrypted: true,
	}); err == nil {
		t.Fatal("ImportBulk(alreadyEncrypted) phải từ chối mật khẩu giải mã chứa '|'")
	}
}

func TestGuestUserAccountsParsingAndService(t *testing.T) {
	store, err := storage.Open(filepath.Join(t.TempDir(), "Data", "app.data"))
	if err != nil {
		t.Fatalf("mở store lỗi: %v", err)
	}
	defer store.Close()

	svc := NewService(store)

	// 1. AddOne chấp nhận acc User... không mật khẩu và vẫn từ chối acc thường / email không mật khẩu.
	added, err := svc.AddOne(AddOneInput{Username: "User987654", Password: "", Server: 7, Note: "acc guest"})
	if err != nil {
		t.Fatalf("AddOne acc User không mật khẩu báo lỗi: %v", err)
	}
	dec, err := crypto.DecryptPassword(added.Password)
	if err != nil || dec != "" {
		t.Fatalf("mật khẩu lưu DB của acc User phải giải mã về chuỗi rỗng, got=%q err=%v", dec, err)
	}
	for _, badUser := range []string{"normal_acc", "user", "user123@gmail.com"} {
		if _, err := svc.AddOne(AddOneInput{Username: badUser, Password: "", Server: 1}); err == nil {
			t.Fatalf("AddOne phải từ chối %q khi bỏ trống mật khẩu", badUser)
		}
	}

	// 2. ImportBulk chấp nhận mọi biến thể acc User không mật khẩu: TK|SV|, TK|SV, User||SV, User||sv7, STT|TK|SV|, Note/Proxy.
	bulkRaw := "User111|2|\nUser222|3\nUser333||7\nuser444||sv12\n"
	n, err := svc.ImportBulk(ImportBulkInput{RawText: bulkRaw, Format: FormatTkSvMk})
	if err != nil || n != 4 {
		t.Fatalf("ImportBulk acc User (FormatTkSvMk) lỗi: n=%d err=%v", n, err)
	}
	if n2, err := svc.ImportBulk(ImportBulkInput{
		RawText: "1|User555|5||ghi chu guest|SOCKS5:10.0.0.5:1080:u:p",
		Format:  FormatSttTkSvMkNoteProxy,
	}); err != nil || n2 != 1 {
		t.Fatalf("ImportBulk acc User (FormatSttTkSvMkNoteProxy) lỗi: n=%d err=%v", n2, err)
	}
	// Hỗ trợ cờ AlreadyEncrypted khi dòng là acc User mật khẩu rỗng.
	if n3, err := svc.ImportBulk(ImportBulkInput{
		RawText:          "User666|6|",
		Format:           FormatTkSvMk,
		AlreadyEncrypted: true,
	}); err != nil || n3 != 1 {
		t.Fatalf("ImportBulk acc User (AlreadyEncrypted) lỗi: n=%d err=%v", n3, err)
	}
	// Vẫn chặn acc thường bỏ trống mật khẩu khi ImportBulk.
	if _, err := svc.ImportBulk(ImportBulkInput{RawText: "regular_acc|1|", Format: FormatTkSvMk}); err == nil {
		t.Fatal("ImportBulk phải từ chối acc thường không mật khẩu")
	}

	// Kiểm chứng dữ liệu lưu trong DB khớp từng server & password rỗng.
	all, err := store.ListAccounts()
	if err != nil {
		t.Fatalf("ListAccounts lỗi: %v", err)
	}
	if len(all) != 7 {
		t.Fatalf("cần 7 acc trong DB, nhận %d", len(all))
	}
	wantServers := []int{7, 2, 3, 7, 12, 5, 6}
	for i, acc := range all {
		if acc.Server != wantServers[i] {
			t.Fatalf("acc[%d] (%s) server=%d, want %d", i, acc.Username, acc.Server, wantServers[i])
		}
		pw, decErr := crypto.DecryptPassword(acc.Password)
		if decErr != nil || pw != "" {
			t.Fatalf("acc[%d] (%s) password giải mã=%q err=%v", i, acc.Username, pw, decErr)
		}
	}
}
