// Package account xử lý nghiệp vụ quản lý tài khoản Ngọc Rồng Online (nhập hàng loạt, kiểm proxy, che hiển thị).
// File parser.go hỗ trợ đầy đủ 8 định dạng nhập tài khoản chuẩn cách nhau bởi dấu '|' và kiểm định dạng Proxy.
// Hàm chính: ParseBulkAccounts, ValidateProxyLine, ParseProxyLines.
package account

import (
	"errors"
	"fmt"
	"strconv"
	"strings"
)

// ImportFormat đại diện cho 8 định dạng nhập tài khoản cách nhau bởi dấu '|'.
type ImportFormat string

const (
	FormatSttTkSvMk          ImportFormat = "stt_tk_sv_mk"            // STT|TK|SV|MK
	FormatTkSvMk             ImportFormat = "tk_sv_mk"                // TK|SV|MK (mặc định)
	FormatSttTkSvMkNote      ImportFormat = "stt_tk_sv_mk_note"       // STT|TK|SV|MK|NOTE
	FormatTkSvMkNote         ImportFormat = "tk_sv_mk_note"           // TK|SV|MK|NOTE
	FormatSttTkSvMkNoteProxy ImportFormat = "stt_tk_sv_mk_note_proxy" // STT|TK|SV|MK|NOTE|PROXY
	FormatTkSvMkNoteProxy    ImportFormat = "tk_sv_mk_note_proxy"     // TK|SV|MK|NOTE|PROXY
	FormatSttTkSvMkProxy     ImportFormat = "stt_tk_sv_mk_proxy"      // STT|TK|SV|MK|PROXY
	FormatTkSvMkProxy        ImportFormat = "tk_sv_mk_proxy"          // TK|SV|MK|PROXY
)

// ParsedAccount chứa dữ liệu thô trích từ một dòng văn bản nhập hàng loạt.
type ParsedAccount struct {
	Username string
	Password string
	Server   int
	Note     string
	Proxy    string
}

// ParseBulkAccounts phân tích nội dung nhiều dòng theo 1 trong 8 định dạng chuẩn.
func ParseBulkAccounts(rawText string, format ImportFormat) ([]ParsedAccount, error) {
	lines := strings.Split(strings.ReplaceAll(rawText, "\r\n", "\n"), "\n")
	var result []ParsedAccount

	for idx, line := range lines {
		trimmed := strings.TrimSpace(line)
		if trimmed == "" {
			continue
		}
		acc, err := parseOneLine(trimmed, format)
		if err != nil {
			return nil, fmt.Errorf("dòng %d không hợp lệ: %w", idx+1, err)
		}
		result = append(result, acc)
	}

	if len(result) == 0 {
		return nil, errors.New("không có dòng tài khoản nào để thêm")
	}
	return result, nil
}

// IsGuestUsername kiểm tra tài khoản chơi thử / User ảo của TeaMobi (dạng User123456..., không có '@').
// Các tài khoản này đăng nhập bằng cờ type=1 không cần mật khẩu.
func IsGuestUsername(username string) bool {
	u := strings.TrimSpace(username)
	if len(u) < 5 || strings.Contains(u, "@") {
		return false
	}
	return strings.HasPrefix(strings.ToLower(u), "user")
}

// ParseServerToken phân giải mã máy chủ dạng số ("1".."22") hoặc nhãn thân thiện
// khớp 1-1 bảng NRlink3 ("sv1".."sv12", "super1"=16, "super2"=17, "sv13"=18, "vip2"=19, "sv14"=20, "sv15"=21, "super3"=22).
func ParseServerToken(raw string) (int, error) {
	s := strings.TrimSpace(raw)
	if s == "" {
		return 0, fmt.Errorf("máy chủ không được để trống")
	}
	if n, err := strconv.Atoi(s); err == nil {
		if n <= 0 {
			return 0, fmt.Errorf("máy chủ phải là số nguyên dương (nhận %q)", raw)
		}
		return n, nil
	}
	low := strings.ToLower(strings.ReplaceAll(strings.ReplaceAll(s, " ", ""), "_", ""))
	switch low {
	case "super1", "sp1", "s1":
		return 16, nil
	case "super2", "sp2", "s2":
		return 17, nil
	case "vip2":
		return 19, nil
	case "super3", "sp3", "s3":
		return 22, nil
	case "sv13", "vt13", "vutru13":
		return 18, nil
	case "sv14", "vt14", "vutru14":
		return 20, nil
	case "sv15", "vt15", "vutru15":
		return 21, nil
	}
	for _, prefix := range []string{"sv", "vt", "vutru", "server"} {
		if strings.HasPrefix(low, prefix) {
			rest := strings.TrimPrefix(low, prefix)
			if n, err := strconv.Atoi(rest); err == nil && n >= 1 && n <= 12 {
				return n, nil
			}
		}
	}
	return 0, fmt.Errorf("máy chủ không hợp lệ (nhận %q)", raw)
}

func parseOneLine(line string, format ImportFormat) (ParsedAccount, error) {
	parts := strings.Split(line, "|")
	// Cho phép nhập tắt tài khoản User ảo không mật khẩu ở mọi kiểu phổ biến:
	// "User123|22", "User123|sv4", "User123|super3", "User123||sv4", "User123||22",
	// "1|User123|22", "1|User123||sv4".
	if (format == FormatTkSvMk || format == "") && IsGuestUsername(parts[0]) {
		if len(parts) == 2 {
			parts = []string{parts[0], parts[1], ""}
		} else if len(parts) == 3 && strings.TrimSpace(parts[1]) == "" && strings.TrimSpace(parts[2]) != "" {
			if _, err := ParseServerToken(parts[2]); err == nil {
				parts = []string{parts[0], parts[2], ""}
			}
		}
	} else if format == FormatSttTkSvMk && len(parts) >= 2 && IsGuestUsername(parts[1]) {
		if len(parts) == 3 {
			parts = []string{parts[0], parts[1], parts[2], ""}
		} else if len(parts) == 4 && strings.TrimSpace(parts[2]) == "" && strings.TrimSpace(parts[3]) != "" {
			if _, err := ParseServerToken(parts[3]); err == nil {
				parts = []string{parts[0], parts[1], parts[3], ""}
			}
		}
	}
	switch format {
	case FormatSttTkSvMk:
		return buildParsed(parts, 4, 1, 3, 2, -1, -1)
	case FormatTkSvMk, "":
		return buildParsed(parts, 3, 0, 2, 1, -1, -1)
	case FormatSttTkSvMkNote:
		return buildParsed(parts, 5, 1, 3, 2, 4, -1)
	case FormatTkSvMkNote:
		return buildParsed(parts, 4, 0, 2, 1, 3, -1)
	case FormatSttTkSvMkNoteProxy:
		return buildParsed(parts, 6, 1, 3, 2, 4, 5)
	case FormatTkSvMkNoteProxy:
		return buildParsed(parts, 5, 0, 2, 1, 3, 4)
	case FormatSttTkSvMkProxy:
		return buildParsed(parts, 5, 1, 3, 2, -1, 4)
	case FormatTkSvMkProxy:
		return buildParsed(parts, 4, 0, 2, 1, -1, 3)
	default:
		return ParsedAccount{}, fmt.Errorf("định dạng nhập không được hỗ trợ: %s", format)
	}
}

func buildParsed(parts []string, minLen, userIdx, passIdx, svIdx, noteIdx, proxyIdx int) (ParsedAccount, error) {
	if len(parts) < minLen {
		return ParsedAccount{}, fmt.Errorf("thiếu cột dữ liệu (cần ít nhất %d cột)", minLen)
	}
	sv, err := ParseServerToken(parts[svIdx])
	if err != nil {
		return ParsedAccount{}, err
	}
	acc := ParsedAccount{
		Username: strings.TrimSpace(parts[userIdx]),
		Password: strings.TrimSpace(parts[passIdx]),
		Server:   sv,
	}
	if noteIdx >= 0 {
		acc.Note = strings.TrimSpace(parts[noteIdx])
	}
	if proxyIdx >= 0 {
		acc.Proxy = strings.TrimSpace(parts[proxyIdx])
	}
	if acc.Username == "" || (acc.Password == "" && !IsGuestUsername(acc.Username)) {
		return ParsedAccount{}, errors.New("tài khoản và mật khẩu không được để trống")
	}
	return acc, nil
}
