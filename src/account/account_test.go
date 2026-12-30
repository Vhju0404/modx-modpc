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
	validCases := []struct {
		in   string
		want string
	}{
		{"http:127.0.0.1:8080:user:pass", "http:127.0.0.1:8080:user:pass"},
		{"socks5:10.0.0.1:1080:user:pass", "socks5:10.0.0.1:1080:user:pass"},
		{"socks5://u-country-VN-session-abc:p1234@lite.proxy.example:9696", "socks5:lite.proxy.example:9696:u-country-VN-session-abc:p1234"},
		{"SOCKS5H://user1:pass1@proxy.example.io:1080/", "socks5:proxy.example.io:1080:user1:pass1"},
		{"http://user2:pass2@1.2.3.4:8080", "http:1.2.3.4:8080:user2:pass2"},
		{"https://user3:p@ss:3@1.2.3.4:8443", "http:1.2.3.4:8443:user3:p@ss:3"},
		{"socks5://10.0.0.2:1080", "socks5:10.0.0.2:1080"},
		{"http://10.0.0.2:8080", "http:10.0.0.2:8080"},
		{"http:1.1.1.1:80", "http:1.1.1.1:80"},
		{"socks5:1.1.1.1:1080", "socks5:1.1.1.1:1080"},
		{"user4:pass4@5.6.7.8:3128", "http:5.6.7.8:3128:user4:pass4"},
		{"socks5:user5:pass5@5.6.7.8:1080", "socks5:5.6.7.8:1080:user5:pass5"},
		{"5.6.7.8:8080:user6:pass6", "http:5.6.7.8:8080:user6:pass6"},
		{"5.6.7.8:8080", "http:5.6.7.8:8080"},
	}
	for _, tc := range validCases {
		if err := ValidateProxyLine(tc.in); err != nil {
			t.Fatalf("proxy hợp lệ %q bị báo lỗi: %v", tc.in, err)
		}
		got := NormalizeProxyLine(tc.in)
		if got != tc.want {
			t.Fatalf("NormalizeProxyLine(%q) = %q, want %q", tc.in, got, tc.want)
		}
		// Bất biến round-trip: chuẩn hóa lại chuỗi chuẩn (kể cả mật khẩu chứa '@' và ':') phải giữ nguyên 100%.
		if err := ValidateProxyLine(got); err != nil {
			t.Fatalf("round-trip ValidateProxyLine(%q) lỗi: %v", got, err)
		}
		if got2 := NormalizeProxyLine(got); got2 != tc.want {
			t.Fatalf("round-trip NormalizeProxyLine(%q) = %q, want %q", got, got2, tc.want)
		}
	}
	badCases := []string{
		"",
		"ftp:1.1.1.1:21:u:p",
		"ftp://u:p@1.1.1.1:21",
		"socks4://1.1.1.1:1080",
		"http::80:u:p",
		"socks5://u:p@:9696",
		"http:127.0.0.1:not_a_port:u:p",
		"http:127.0.0.1:0:u:p",
		"socks5:127.0.0.1:65536:u:p",
		"http:127.0.0.1 :8080:u:p",
		"socks5://u:p@host_no_port",
		"socks5://:onlypass@1.1.1.1:1080",
		"socks5:1.1.1.1:1080:onlyuser",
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

func TestGuestUserAllowsEmptyPasswordAcrossAddOneAndBulk(t *testing.T) {
	store, err := storage.Open(filepath.Join(t.TempDir(), "Data", "app.data"))
	if err != nil {
		t.Fatalf("mở store lỗi: %v", err)
	}
	defer store.Close()

	svc := NewService(store)

	// 1. AddOne: User ảo để trống mật khẩu phải hợp lệ, giải mã ra chuỗi rỗng.
	guest, err := svc.AddOne(AddOneInput{Username: "User1000000010", Password: "", Server: 22})
	if err != nil {
		t.Fatalf("AddOne phải cho phép User ảo không mật khẩu: %v", err)
	}
	dec, err := crypto.DecryptPassword(guest.Password)
	if err != nil || dec != "" {
		t.Fatalf("mật khẩu giải mã của User ảo phải là chuỗi rỗng, got=%q err=%v", dec, err)
	}

	// Tài khoản thường (email/sđt) để trống mật khẩu vẫn phải bị từ chối.
	if _, err := svc.AddOne(AddOneInput{Username: "user@gmail.com", Password: "", Server: 1}); err == nil {
		t.Fatal("AddOne phải từ chối email để trống mật khẩu")
	}
	if _, err := svc.AddOne(AddOneInput{Username: "0121865202", Password: "", Server: 1}); err == nil {
		t.Fatal("AddOne phải từ chối SĐT để trống mật khẩu")
	}

	// 2. ImportBulk: hỗ trợ đủ dạng User|SV, User|SV|, STT|User|SV, User|SV||note, User|SV||proxy
	n, err := svc.ImportBulk(ImportBulkInput{
		RawText: "User1000000011|22\nUser1000000012|22|\n",
		Format:  FormatTkSvMk,
	})
	if err != nil || n != 2 {
		t.Fatalf("ImportBulk TK|SV|MK cho User ảo lỗi: n=%d err=%v", n, err)
	}
	n2, err := svc.ImportBulk(ImportBulkInput{
		RawText: "1|User1000000013|22\n2|User1000000014|22|\n",
		Format:  FormatSttTkSvMk,
	})
	if err != nil || n2 != 2 {
		t.Fatalf("ImportBulk STT|TK|SV|MK cho User ảo lỗi: n=%d err=%v", n2, err)
	}
	n3, err := svc.ImportBulk(ImportBulkInput{
		RawText: "User1000000015|22||acc ao|http:1.1.1.1:8080:u:p\n",
		Format:  FormatTkSvMkNoteProxy,
	})
	if err != nil || n3 != 1 {
		t.Fatalf("ImportBulk full cho User ảo lỗi: n=%d err=%v", n3, err)
	}
	// Hỗ trợ thêm kiểu xuất từ Auto Up Zin: User||sv4, User||super3, User|sv7, 1|User||super3
	n4, err := svc.ImportBulk(ImportBulkInput{
		RawText: "User1000000021||sv4\nUser1000000022||super3\nUser1000000023|sv7\nUser1000000024||22\n",
		Format:  FormatTkSvMk,
	})
	if err != nil || n4 != 4 {
		t.Fatalf("ImportBulk User||sv / User||super3 lỗi: n=%d err=%v", n4, err)
	}
	all, err := store.ListAccounts()
	if err != nil {
		t.Fatalf("ListAccounts lỗi: %v", err)
	}
	tail := all[len(all)-4:]
	wantSvs := []int{4, 22, 7, 22}
	for i, want := range wantSvs {
		if tail[i].Server != want {
			t.Fatalf("dòng %d (%s): want sv=%d, got sv=%d", i, tail[i].Username, want, tail[i].Server)
		}
	}
	n5, err := svc.ImportBulk(ImportBulkInput{
		RawText: "1|User1000000025||super3\n2|User1000000026|sv13\n",
		Format:  FormatSttTkSvMk,
	})
	if err != nil || n5 != 2 {
		t.Fatalf("ImportBulk STT|User||super3 / sv13 lỗi: n=%d err=%v", n5, err)
	}
	if _, err := svc.ImportBulk(ImportBulkInput{
		RawText: "normal_acc|22|\n",
		Format:  FormatTkSvMk,
	}); err == nil {
		t.Fatal("ImportBulk phải từ chối tài khoản thường để trống mật khẩu")
	}
}
