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

// IsGuestUsername trả về true nếu tên tài khoản là dạng acc User/khách (bắt đầu bằng "user", có hậu tố và không phải email).
func IsGuestUsername(username string) bool {
	u := strings.TrimSpace(username)
	if len(u) <= 4 || strings.Contains(u, "@") {
		return false
	}
	return strings.HasPrefix(strings.ToLower(u), "user")
}

// IsGuestAccount trả về true nếu tài khoản là acc User đăng nhập không cần mật khẩu (type = 1).
func IsGuestAccount(username, password string) bool {
	return strings.TrimSpace(password) == "" && IsGuestUsername(username)
}

func parseServerNumber(raw string) (int, error) {
	s := strings.TrimSpace(raw)
	if sv, err := strconv.Atoi(s); err == nil && sv > 0 {
		return sv, nil
	}
	lower := strings.ToLower(s)
	if strings.HasPrefix(lower, "sv") && len(lower) > 2 {
		if sv, err := strconv.Atoi(strings.TrimSpace(s[2:])); err == nil && sv > 0 {
			return sv, nil
		}
	}
	return 0, fmt.Errorf("máy chủ phải là số nguyên dương (nhận %q)", raw)
}

func parseOneLine(line string, format ImportFormat) (ParsedAccount, error) {
	parts := strings.Split(line, "|")
	switch format {
	case FormatSttTkSvMk:
		return buildParsed(parts, 4, 1, 3, 2, -1, -1)
	case FormatTkSvMk, "":
		// Hỗ trợ thêm định dạng acc User xuất từ tool Up SM / Reg User: User...||7, User...||sv7 hoặc User...|7.
		if len(parts) == 3 && strings.TrimSpace(parts[1]) == "" && IsGuestUsername(parts[0]) {
			if _, err := parseServerNumber(parts[2]); err == nil {
				return buildParsed(parts, 3, 0, 1, 2, -1, -1)
			}
		}
		if len(parts) == 2 && IsGuestUsername(parts[0]) {
			return buildParsed([]string{parts[0], parts[1], ""}, 3, 0, 2, 1, -1, -1)
		}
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
	sv, err := parseServerNumber(parts[svIdx])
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

// ValidateProxyLine kiểm tra định dạng chuẩn: http:host:port:user:pass hoặc socks5:host:port:user:pass.
func ValidateProxyLine(line string) error {
	parts := strings.Split(strings.TrimSpace(line), ":")
	if len(parts) != 5 {
		return errors.New("Proxy không hợp lệ, cần theo định dạng: http:host:port:user:pass hoặc socks5:host:port:user:pass")
	}
	scheme := strings.ToLower(strings.TrimSpace(parts[0]))
	if scheme != "http" && scheme != "socks5" {
		return errors.New("Proxy chỉ hỗ trợ giao thức http hoặc socks5")
	}
	host := parts[1]
	if strings.TrimSpace(host) == "" || strings.ContainsAny(host, " \t\r\n") {
		return errors.New("host của Proxy không hợp lệ")
	}
	port, err := strconv.Atoi(strings.TrimSpace(parts[2]))
	if err != nil || port < 1 || port > 65535 {
		return errors.New("cổng (port) của Proxy phải là số nguyên từ 1 đến 65535")
	}
	return nil
}

// NormalizeProxyLine chuẩn hóa phần giao thức (scheme) của chuỗi Proxy về chữ thường (http:/socks5:),
// giữ nguyên hoa/thường của host, user và mật khẩu.
func NormalizeProxyLine(line string) string {
	trimmed := strings.TrimSpace(line)
	if trimmed == "" {
		return ""
	}
	idx := strings.IndexByte(trimmed, ':')
	if idx <= 0 {
		return trimmed
	}
	scheme := strings.ToLower(strings.TrimSpace(trimmed[:idx]))
	if scheme == "http" || scheme == "socks5" {
		return scheme + trimmed[idx:]
	}
	return trimmed
}

// ParseProxyLines tách văn bản nhiều dòng, kiểm tra hợp lệ và chuẩn hóa scheme Proxy về chữ thường.
func ParseProxyLines(rawText string) ([]string, error) {
	lines := strings.Split(strings.ReplaceAll(rawText, "\r\n", "\n"), "\n")
	var proxies []string
	for idx, line := range lines {
		trimmed := strings.TrimSpace(line)
		if trimmed == "" {
			continue
		}
		if err := ValidateProxyLine(trimmed); err != nil {
			return nil, fmt.Errorf("dòng %d: %w", idx+1, err)
		}
		proxies = append(proxies, NormalizeProxyLine(trimmed))
	}
	if len(proxies) == 0 {
		return nil, errors.New("vui lòng nhập ít nhất 1 dòng Proxy")
	}
	return proxies, nil
}
