// File crypto_test.go kiểm thử đơn vị cho 3DES-ECB và UTF-8 HEX.
package crypto

import "testing"

func TestTripleDESRoundTrip(t *testing.T) {
	cases := []string{
		"123456",
		"MatKhau@Test!2026",
		"a",
		"12345678",
		"Tiếng Việt UTF-8",
		"",
	}

	for _, plain := range cases {
		enc, err := EncryptPassword(plain)
		if err != nil {
			t.Fatalf("EncryptPassword(%q) lỗi: %v", plain, err)
		}
		dec, err := DecryptPassword(enc)
		if err != nil {
			t.Fatalf("DecryptPassword(%q) lỗi: %v", enc, err)
		}
		if dec != plain {
			t.Fatalf("giải mã sai: got %q, want %q", dec, plain)
		}
	}
}

func TestTripleDESMatchesDotNet(t *testing.T) {
	vectors := []struct {
		plain  string
		expect string
	}{
		{"123456", "yAlxXavLgpA="},
		{"test_pass_123", "KxvDcAOZojbaaCbPOIo6tQ=="},
		{"Tiếng Việt UTF-8", "NmX0cmrtjLYqZTkCYcrTfDOxsONMx9rN"},
	}

	for _, tc := range vectors {
		got, err := EncryptPassword(tc.plain)
		if err != nil {
			t.Fatalf("EncryptPassword(%q) lỗi: %v", tc.plain, err)
		}
		if got != tc.expect {
			t.Fatalf("không khớp .NET cho %q: got %q, want %q", tc.plain, got, tc.expect)
		}
		plain, err := DecryptPassword(tc.expect)
		if err != nil {
			t.Fatalf("DecryptPassword(%q) lỗi: %v", tc.expect, err)
		}
		if plain != tc.plain {
			t.Fatalf("giải mã vector .NET sai: got %q, want %q", plain, tc.plain)
		}
	}
}

func TestDecryptPasswordInvalidInputs(t *testing.T) {
	invalid := []string{"not-base64!!!", "", "AAAA"}
	for _, s := range invalid {
		if _, err := DecryptPassword(s); err == nil {
			t.Fatalf("kỳ vọng lỗi với đầu vào không hợp lệ %q", s)
		}
	}
}

func TestHexCodec(t *testing.T) {
	plain := "MOD X · H TEAM|ModPC|OpenSource"
	encoded := EncodeUTF8Hex(plain)
	decoded, err := DecodeUTF8Hex(encoded)
	if err != nil {
		t.Fatalf("DecodeUTF8Hex lỗi: %v", err)
	}
	if decoded != plain {
		t.Fatalf("HEX roundtrip sai: got %q, want %q", decoded, plain)
	}
	if _, err := DecodeUTF8Hex("ZZZ"); err == nil {
		t.Fatal("kỳ vọng lỗi khi giải mã chuỗi HEX hỏng")
	}
}
