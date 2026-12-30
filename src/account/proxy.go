// File proxy.go cung cấp 1 nguồn sự thật duy nhất (SSOT) để kiểm định và chuẩn hóa chuỗi Proxy
// từ mọi định dạng phổ biến (URL socks5://user:pass@host:port, http://..., user:pass@host:port,
// socks5:host:port:user:pass, http:host:port:user:pass, host:port:user:pass, host:port)
// về định dạng chuẩn cho lưu trữ và truyền xuống Unity Client (scheme:host:port[:user:pass]).
package account

import (
	"crypto/rand"
	"errors"
	"fmt"
	"regexp"
	"strconv"
	"strings"
)

// ProxySpec biểu diễn một cấu hình Proxy đã được phân tích và kiểm định.
type ProxySpec struct {
	Scheme string // "http" hoặc "socks5"
	Host   string
	Port   int
	User   string
	Pass   string
}

// Canonical xuất chuỗi Proxy chuẩn gửi cho Unity Client (ProxyInfo) và lưu vào app.data:
// - Có xác thực: scheme:host:port:user:pass
// - Không xác thực: scheme:host:port
func (p ProxySpec) Canonical() string {
	if p.User != "" || p.Pass != "" {
		return fmt.Sprintf("%s:%s:%d:%s:%s", p.Scheme, p.Host, p.Port, p.User, p.Pass)
	}
	return fmt.Sprintf("%s:%s:%d", p.Scheme, p.Host, p.Port)
}

const proxyFormatHelp = "Proxy không hợp lệ, hỗ trợ: socks5://user:pass@host:port, http://user:pass@host:port, socks5:host:port:user:pass, http:host:port:user:pass hoặc host:port:user:pass"

// ParseProxyLine phân tích 1 dòng Proxy từ mọi định dạng phổ biến về ProxySpec hợp lệ.
func ParseProxyLine(raw string) (ProxySpec, error) {
	s := strings.TrimSpace(raw)
	if s == "" {
		return ProxySpec{}, errors.New(proxyFormatHelp)
	}
	if strings.ContainsAny(s, "\r\n|") {
		return ProxySpec{}, errors.New("chuỗi Proxy không được chứa ký tự xuống dòng hoặc '|'")
	}

	scheme := ""
	explicitScheme := false
	rest := s

	// 1. Dạng URL có "://" (vd: socks5://user:pass@host:port, socks5h://..., http://..., https://...)
	if idx := strings.Index(rest, "://"); idx >= 0 {
		rawScheme := strings.ToLower(strings.TrimSpace(rest[:idx]))
		normScheme, err := normalizeProxySchemeName(rawScheme)
		if err != nil {
			return ProxySpec{}, err
		}
		scheme = normScheme
		explicitScheme = true
		rest = strings.TrimRight(rest[idx+3:], "/")
		if rest == "" {
			return ProxySpec{}, errors.New(proxyFormatHelp)
		}
		return parseURLRemainder(scheme, rest)
	}

	// 2. Dạng chuẩn có scheme + host:port (vd: socks5:host:port:user:pass, http:host:port) — kiểm tra TRƯỚC nhánh '@'
	//    để giữ nguyên ký tự '@' trong mật khẩu khi round-trip (NormalizeProxyLine(NormalizeProxyLine(x)) == x).
	if firstColon := strings.IndexByte(rest, ':'); firstColon > 0 {
		firstTok := strings.ToLower(strings.TrimSpace(rest[:firstColon]))
		if norm, err := normalizeProxySchemeName(firstTok); err == nil {
			afterScheme := rest[firstColon+1:]
			parts := strings.SplitN(afterScheme, ":", 4)
			if len(parts) == 2 || len(parts) == 4 {
				if pNum, pErr := strconv.Atoi(parts[1]); pErr == nil && pNum >= 1 && pNum <= 65535 && !strings.ContainsAny(parts[0], " \t\r\n/\\@") && strings.TrimSpace(parts[0]) != "" {
					if len(parts) == 2 {
						return validateAndBuildProxy(norm, parts[0], parts[1], "", "")
					}
					return validateAndBuildProxy(norm, parts[0], parts[1], parts[2], parts[3])
				}
			}
		}
	}

	// 3. Dạng chứa '@' không có "://" (vd: user:pass@host:port, socks5:user:pass@host:port, http:user:pass@host:port)
	if at := strings.LastIndexByte(rest, '@'); at >= 0 {
		left := rest[:at]
		hostPort := rest[at+1:]
		if c := strings.IndexByte(left, ':'); c > 0 {
			cand := strings.ToLower(strings.TrimSpace(left[:c]))
			if norm, err := normalizeProxySchemeName(cand); err == nil {
				afterPrefix := left[c+1:]
				if strings.Contains(afterPrefix, ":") {
					scheme = norm
					explicitScheme = true
					left = afterPrefix
				}
			} else if isKnownUnsupportedScheme(cand) {
				return ProxySpec{}, fmt.Errorf("Proxy chỉ hỗ trợ giao thức http hoặc socks5 (nhận %q)", cand)
			}
		}
		if !explicitScheme {
			scheme = "http"
		}
		return buildProxyFromParts(scheme, hostPort, left, true)
	}

	// 4. Dạng phân tách bằng dấu ':' (chuẩn cũ Mod PC + phổ biến tool Việt):
	//    - scheme:host:port:user:pass (5 khúc — giữ nguyên dấu ':' trong pass nếu có)
	//    - scheme:host:port (3 khúc, không auth)
	//    - host:port:user:pass (4 khúc, mặc định http)
	//    - host:port (2 khúc, mặc định http)
	firstColon := strings.IndexByte(rest, ':')
	if firstColon <= 0 {
		return ProxySpec{}, errors.New(proxyFormatHelp)
	}
	firstTok := strings.ToLower(strings.TrimSpace(rest[:firstColon]))
	if norm, err := normalizeProxySchemeName(firstTok); err == nil {
		scheme = norm
		afterScheme := rest[firstColon+1:]
		parts := strings.SplitN(afterScheme, ":", 4)
		switch len(parts) {
		case 2:
			return validateAndBuildProxy(scheme, parts[0], parts[1], "", "")
		case 4:
			return validateAndBuildProxy(scheme, parts[0], parts[1], parts[2], parts[3])
		default:
			return ProxySpec{}, errors.New(proxyFormatHelp)
		}
	}
	if isKnownUnsupportedScheme(firstTok) {
		return ProxySpec{}, fmt.Errorf("Proxy chỉ hỗ trợ giao thức http hoặc socks5 (nhận %q)", firstTok)
	}

	parts := strings.SplitN(rest, ":", 4)
	switch len(parts) {
	case 2:
		return validateAndBuildProxy("http", parts[0], parts[1], "", "")
	case 4:
		return validateAndBuildProxy("http", parts[0], parts[1], parts[2], parts[3])
	default:
		return ProxySpec{}, errors.New(proxyFormatHelp)
	}
}

func parseURLRemainder(scheme, rest string) (ProxySpec, error) {
	if at := strings.LastIndexByte(rest, '@'); at >= 0 {
		return buildProxyFromParts(scheme, rest[at+1:], rest[:at], true)
	}
	return buildProxyFromParts(scheme, rest, "", false)
}

func buildProxyFromParts(scheme, hostPort, userInfo string, hasAt bool) (ProxySpec, error) {
	hostPort = strings.TrimRight(hostPort, "/")
	colon := strings.LastIndexByte(hostPort, ':')
	if colon <= 0 {
		return ProxySpec{}, errors.New(proxyFormatHelp)
	}
	host := hostPort[:colon]
	portStr := hostPort[colon+1:]

	user, pass := "", ""
	if hasAt {
		if uc := strings.IndexByte(userInfo, ':'); uc >= 0 {
			user = userInfo[:uc]
			pass = userInfo[uc+1:]
		} else {
			user = userInfo
		}
	}
	return validateAndBuildProxy(scheme, host, portStr, user, pass)
}

func validateAndBuildProxy(scheme, host, portStr, user, pass string) (ProxySpec, error) {
	if strings.TrimSpace(host) == "" || strings.ContainsAny(host, " \t\r\n/\\@") {
		return ProxySpec{}, errors.New("host của Proxy không hợp lệ")
	}
	if strings.TrimSpace(portStr) != portStr {
		return ProxySpec{}, errors.New("cổng (port) của Proxy không hợp lệ")
	}
	port, err := strconv.Atoi(portStr)
	if err != nil || port < 1 || port > 65535 {
		return ProxySpec{}, errors.New("cổng (port) của Proxy phải là số nguyên từ 1 đến 65535")
	}
	if user == "" && pass != "" {
		return ProxySpec{}, errors.New("Proxy có mật khẩu nhưng thiếu tên đăng nhập")
	}
	if scheme == "socks5" && (len(user) > 255 || len(pass) > 255) {
		return ProxySpec{}, errors.New("tên đăng nhập / mật khẩu SOCKS5 vượt quá giới hạn 255 byte (RFC 1929)")
	}
	return ProxySpec{
		Scheme: scheme,
		Host:   host,
		Port:   port,
		User:   user,
		Pass:   pass,
	}, nil
}

func normalizeProxySchemeName(raw string) (string, error) {
	switch raw {
	case "http", "https":
		return "http", nil
	case "socks5", "socks5h":
		return "socks5", nil
	default:
		return "", fmt.Errorf("Proxy chỉ hỗ trợ giao thức http hoặc socks5 (nhận %q)", raw)
	}
}

func isKnownUnsupportedScheme(tok string) bool {
	switch tok {
	case "ftp", "ftps", "socks", "socks4", "socks4a", "ssh", "ws", "wss":
		return true
	default:
		return false
	}
}

// ValidateProxyLine kiểm tra tính hợp lệ của 1 dòng Proxy ở mọi định dạng được hỗ trợ.
func ValidateProxyLine(line string) error {
	_, err := ParseProxyLine(line)
	return err
}

// NormalizeProxyLine chuẩn hóa chuỗi Proxy về dạng chuẩn scheme:host:port[:user:pass]
// (giữ nguyên chuỗi gốc đã trim nếu không phân tích được để tầng gọi xử lý fail-closed).
func NormalizeProxyLine(line string) string {
	trimmed := strings.TrimSpace(line)
	if trimmed == "" || strings.EqualFold(trimmed, "null") {
		return ""
	}
	spec, err := ParseProxyLine(trimmed)
	if err != nil {
		return trimmed
	}
	return spec.Canonical()
}

// ParseProxyLines tách văn bản nhiều dòng, kiểm tra hợp lệ và chuẩn hóa toàn bộ Proxy về dạng chuẩn.
func ParseProxyLines(rawText string) ([]string, error) {
	lines := strings.Split(strings.ReplaceAll(rawText, "\r\n", "\n"), "\n")
	var proxies []string
	for idx, line := range lines {
		trimmed := strings.TrimSpace(line)
		if trimmed == "" {
			continue
		}
		spec, err := ParseProxyLine(trimmed)
		if err != nil {
			return nil, fmt.Errorf("dòng %d: %w", idx+1, err)
		}
		proxies = append(proxies, spec.Canonical())
	}
	if len(proxies) == 0 {
		return nil, errors.New("vui lòng nhập ít nhất 1 dòng Proxy")
	}
	return proxies, nil
}

var stickySessionRe = regexp.MustCompile(`(?i)(-session-|_session_|session=)([a-z0-9]+)`)

const stickyAlphabet = "abcdefghijklmnopqrstuvwxyz0123456789"

func randomStickyToken(length int, avoid string) string {
	for attempt := 0; attempt < 8; attempt++ {
		buf := make([]byte, length)
		out := make([]byte, length)
		if _, err := rand.Read(buf); err == nil {
			for i := 0; i < length; i++ {
				out[i] = stickyAlphabet[int(buf[i])%len(stickyAlphabet)]
			}
			cand := string(out)
			if cand != avoid {
				return cand
			}
		}
	}
	return "s" + strconv.FormatInt(int64(len(avoid))+1000001, 36)
}

// HasStickySession kiểm tra Proxy có chứa mẫu session xoay IP (-session- / _session_ / {session} / session=) hay không.
func HasStickySession(raw string) bool {
	s := strings.TrimSpace(raw)
	if s == "" {
		return false
	}
	if strings.Contains(strings.ToLower(s), "{session}") {
		return true
	}
	return stickySessionRe.MatchString(s)
}

// ExtractStickyTag trả về nhãn rút gọn của session đang dùng (vd "s:ep47") để hiển thị gọn trên bảng.
func ExtractStickyTag(raw string) string {
	spec, err := ParseProxyLine(raw)
	if err != nil {
		return ""
	}
	for _, field := range []string{spec.User, spec.Pass} {
		if strings.Contains(strings.ToLower(field), "{session}") {
			return "s:auto"
		}
		if m := stickySessionRe.FindStringSubmatch(field); len(m) == 3 {
			tok := m[2]
			if len(tok) > 5 {
				tok = tok[:5]
			}
			return "s:" + tok
		}
	}
	return ""
}

// RotateStickyProxy tạo mã session mới (8 ký tự [a-z0-9] ngẫu nhiên) cho Proxy sticky.
// Nếu là Proxy tĩnh (không có -session- / _session_ / {session} / session=), trả rotated=false và giữ nguyên canonical.
func RotateStickyProxy(raw string) (string, bool, error) {
	spec, err := ParseProxyLine(raw)
	if err != nil {
		return "", false, err
	}
	rotateField := func(val string) (string, bool) {
		if val == "" {
			return val, false
		}
		low := strings.ToLower(val)
		if idx := strings.Index(low, "{session}"); idx >= 0 {
			tok := randomStickyToken(8, "")
			return val[:idx] + tok + val[idx+len("{session}"):], true
		}
		if loc := stickySessionRe.FindStringSubmatchIndex(val); len(loc) == 6 {
			oldTok := val[loc[4]:loc[5]]
			newTok := randomStickyToken(8, oldTok)
			return val[:loc[4]] + newTok + val[loc[5]:], true
		}
		return val, false
	}

	if nextUser, ok := rotateField(spec.User); ok {
		spec.User = nextUser
		return spec.Canonical(), true, nil
	}
	if nextPass, ok := rotateField(spec.Pass); ok {
		spec.Pass = nextPass
		return spec.Canonical(), true, nil
	}
	return spec.Canonical(), false, nil
}

// FormatCompactProxy trả về nhãn Proxy gọn sạch (vd "SOCKS5 · proxy.example.com:9696 [s:ab123]"),
// che toàn bộ user:pass dài ngoằng gây rối mắt trên bảng tài khoản.
func FormatCompactProxy(raw string) string {
	s := strings.TrimSpace(raw)
	if s == "" {
		return ""
	}
	spec, err := ParseProxyLine(s)
	if err != nil {
		if len(s) > 36 {
			return s[:33] + "..."
		}
		return s
	}
	label := fmt.Sprintf("%s · %s:%d", strings.ToUpper(spec.Scheme), spec.Host, spec.Port)
	if tag := ExtractStickyTag(s); tag != "" {
		label += " [" + tag + "]"
	}
	return label
}
