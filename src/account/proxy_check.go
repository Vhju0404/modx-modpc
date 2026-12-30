// File proxy_check.go thực hiện kiểm tra sống/chết (Live/Die) thực tế qua SOCKS5 RFC 1928/1929
// và HTTP CONNECT, trả về Exit IP thật + độ trễ ms, và hỗ trợ đổi IP Proxy cho dàn tài khoản.
package account

import (
	"bufio"
	"context"
	"encoding/base64"
	"encoding/binary"
	"errors"
	"fmt"
	"io"
	"net"
	"strings"
	"sync"
	"time"
)

const (
	proxyCheckWorkers = 12
	proxyCheckTimeout = 8 * time.Second
)

var proxyIPEchoHosts = []string{
	"api.ipify.org",
	"ipv4.icanhazip.com",
	"checkip.amazonaws.com",
}

// ProxyCheckResult chứa kết quả kiểm tra sống/chết cho 1 dòng Proxy.
type ProxyCheckResult struct {
	Index     int    `json:"index"`
	Raw       string `json:"raw"`
	Canonical string `json:"canonical"`
	Compact   string `json:"compact"`
	Sticky    bool   `json:"sticky"`
	Alive     bool   `json:"alive"`
	ExitIP    string `json:"exitIp"`
	LatencyMs int64  `json:"latencyMs"`
	Error     string `json:"error,omitempty"`
}

// AccountProxyCheckResult gắn kết quả Check Live/Die với từng ID tài khoản trong bảng.
type AccountProxyCheckResult struct {
	AccountID int    `json:"accountId"`
	Canonical string `json:"canonical"`
	Compact   string `json:"compact"`
	Sticky    bool   `json:"sticky"`
	Alive     bool   `json:"alive"`
	ExitIP    string `json:"exitIp"`
	LatencyMs int64  `json:"latencyMs"`
	Error     string `json:"error,omitempty"`
}

// RotateProxyItem ghi nhận kết quả xoay session IP cho 1 tài khoản.
type RotateProxyItem struct {
	AccountID  int    `json:"accountId"`
	OldProxy   string `json:"oldProxy"`
	NewProxy   string `json:"newProxy"`
	Compact    string `json:"compact"`
	Rotated    bool   `json:"rotated"`
	LivePushed bool   `json:"livePushed"`
	Note       string `json:"note"`
}

// RotateProxyReport tổng hợp kết quả bấm nút "Đổi IP Proxy".
type RotateProxyReport struct {
	Total      int               `json:"total"`
	Rotated    int               `json:"rotated"`
	LivePushed int               `json:"livePushed"`
	Skipped    int               `json:"skipped"`
	Items      []RotateProxyItem `json:"items"`
}

// CheckProxyLines kiểm tra đồng thời danh sách nhiều dòng Proxy (tối đa 12 luồng song song).
func CheckProxyLines(ctx context.Context, rawText string) []ProxyCheckResult {
	lines := strings.Split(strings.ReplaceAll(rawText, "\r\n", "\n"), "\n")
	type job struct {
		idx int
		raw string
	}
	var jobs []job
	for _, line := range lines {
		t := strings.TrimSpace(line)
		if t == "" {
			continue
		}
		jobs = append(jobs, job{idx: len(jobs), raw: t})
	}
	if len(jobs) == 0 {
		return []ProxyCheckResult{}
	}

	results := make([]ProxyCheckResult, len(jobs))
	sem := make(chan struct{}, proxyCheckWorkers)
	var wg sync.WaitGroup
	for _, jb := range jobs {
		wg.Add(1)
		go func(j job) {
			defer wg.Done()
			select {
			case sem <- struct{}{}:
				defer func() { <-sem }()
			case <-ctx.Done():
				results[j.idx] = ProxyCheckResult{Index: j.idx, Raw: j.raw, Error: "Đã hủy kiểm tra"}
				return
			}
			results[j.idx] = CheckSingleProxy(ctx, j.idx, j.raw)
		}(jb)
	}
	wg.Wait()
	return results
}

// CheckSingleProxy bắt tay thật qua Proxy và đọc Exit IP công khai + đo latency (ms).
func CheckSingleProxy(ctx context.Context, idx int, raw string) ProxyCheckResult {
	res := ProxyCheckResult{Index: idx, Raw: strings.TrimSpace(raw)}
	spec, err := ParseProxyLine(res.Raw)
	if err != nil {
		res.Error = err.Error()
		return res
	}
	res.Canonical = spec.Canonical()
	res.Compact = FormatCompactProxy(res.Canonical)
	res.Sticky = HasStickySession(res.Canonical)

	start := time.Now()
	exitIP, probeErr := ProbeProxyExitIP(ctx, spec, proxyCheckTimeout)
	res.LatencyMs = time.Since(start).Milliseconds()
	if probeErr != nil {
		res.Alive = false
		res.Error = probeErr.Error()
		return res
	}
	res.Alive = true
	res.ExitIP = exitIP
	return res
}

// ProbeProxyExitIP kết nối qua SOCKS5/HTTP CONNECT tới máy chủ echo IP và trả về Exit IP đã kiểm chứng.
func ProbeProxyExitIP(ctx context.Context, spec ProxySpec, timeout time.Duration) (string, error) {
	if timeout <= 0 {
		timeout = proxyCheckTimeout
	}
	var lastErr error
	for _, echoHost := range proxyIPEchoHosts {
		ip, err := probeEchoHost(ctx, spec, echoHost, timeout)
		if err == nil && ip != "" {
			return ip, nil
		}
		lastErr = err
		if ctx.Err() != nil {
			break
		}
	}
	if lastErr == nil {
		lastErr = errors.New("không đọc được Exit IP qua Proxy")
	}
	return "", lastErr
}

func probeEchoHost(ctx context.Context, spec ProxySpec, echoHost string, timeout time.Duration) (string, error) {
	dialer := &net.Dialer{Timeout: timeout}
	addr := net.JoinHostPort(spec.Host, fmt.Sprintf("%d", spec.Port))
	conn, err := dialer.DialContext(ctx, "tcp", addr)
	if err != nil {
		return "", fmt.Errorf("không kết nối được Proxy: %v", err)
	}
	defer conn.Close()
	_ = conn.SetDeadline(time.Now().Add(timeout))

	if spec.Scheme == "http" {
		if err := handshakeHTTPConnect(conn, spec, echoHost, 80); err != nil {
			return "", err
		}
	} else {
		if err := handshakeSocks5(conn, spec, echoHost, 80); err != nil {
			return "", err
		}
	}

	req := fmt.Sprintf("GET / HTTP/1.1\r\nHost: %s\r\nUser-Agent: ModX-Check/1.0\r\nConnection: close\r\n\r\n", echoHost)
	if _, err := conn.Write([]byte(req)); err != nil {
		return "", fmt.Errorf("gửi HTTP qua Proxy thất bại: %v", err)
	}
	rawResp, err := io.ReadAll(io.LimitReader(conn, 2048))
	if err != nil && len(rawResp) == 0 {
		return "", fmt.Errorf("đọc phản hồi IP thất bại: %v", err)
	}
	resp := string(rawResp)
	sep := strings.Index(resp, "\r\n\r\n")
	if sep < 0 {
		return "", errors.New("phản hồi HTTP qua Proxy không hợp lệ")
	}
	body := strings.TrimSpace(resp[sep+4:])
	for _, line := range strings.FieldsFunc(body, func(r rune) bool { return r == '\r' || r == '\n' }) {
		cand := strings.TrimSpace(line)
		if ip := net.ParseIP(cand); ip != nil {
			return ip.String(), nil
		}
	}
	return "", errors.New("không thấy IP hợp lệ trong phản hồi")
}

func handshakeHTTPConnect(conn net.Conn, spec ProxySpec, targetHost string, targetPort int) error {
	var b strings.Builder
	fmt.Fprintf(&b, "CONNECT %s:%d HTTP/1.1\r\nHost: %s:%d\r\n", targetHost, targetPort, targetHost, targetPort)
	if spec.User != "" {
		token := base64.StdEncoding.EncodeToString([]byte(spec.User + ":" + spec.Pass))
		fmt.Fprintf(&b, "Proxy-Authorization: Basic %s\r\n", token)
	}
	b.WriteString("\r\n")
	if _, err := conn.Write([]byte(b.String())); err != nil {
		return fmt.Errorf("HTTP CONNECT write lỗi: %v", err)
	}
	br := bufio.NewReader(conn)
	statusLine, err := br.ReadString('\n')
	if err != nil {
		return fmt.Errorf("HTTP CONNECT đóng sớm: %v", err)
	}
	statusLine = strings.TrimSpace(statusLine)
	for {
		hdr, err := br.ReadString('\n')
		if err != nil {
			return fmt.Errorf("HTTP CONNECT thiếu kết thúc header: %v", err)
		}
		if hdr == "\r\n" || hdr == "\n" {
			break
		}
	}
	if !strings.HasPrefix(strings.ToUpper(statusLine), "HTTP/1.") || !strings.Contains(statusLine, " 200") {
		return fmt.Errorf("HTTP Proxy từ chối: %s", statusLine)
	}
	return nil
}

func handshakeSocks5(conn net.Conn, spec ProxySpec, targetHost string, targetPort int) error {
	hasAuth := spec.User != ""
	var greet []byte
	if hasAuth {
		greet = []byte{5, 2, 0, 2}
	} else {
		greet = []byte{5, 1, 0}
	}
	if _, err := conn.Write(greet); err != nil {
		return fmt.Errorf("SOCKS5 greeting lỗi: %v", err)
	}
	var gResp [2]byte
	if _, err := io.ReadFull(conn, gResp[:]); err != nil || gResp[0] != 5 {
		return errors.New("SOCKS5 greeting phản hồi lỗi")
	}
	if gResp[1] == 2 {
		if !hasAuth {
			return errors.New("SOCKS5 yêu cầu user/pass")
		}
		u := []byte(spec.User)
		p := []byte(spec.Pass)
		if len(u) > 255 || len(p) > 255 {
			return errors.New("user/pass SOCKS5 vượt quá 255 byte")
		}
		pkt := make([]byte, 0, 3+len(u)+len(p))
		pkt = append(pkt, 1, byte(len(u)))
		pkt = append(pkt, u...)
		pkt = append(pkt, byte(len(p)))
		pkt = append(pkt, p...)
		if _, err := conn.Write(pkt); err != nil {
			return fmt.Errorf("SOCKS5 auth gửi lỗi: %v", err)
		}
		var aResp [2]byte
		if _, err := io.ReadFull(conn, aResp[:]); err != nil || aResp[1] != 0 {
			return errors.New("xác thực SOCKS5 thất bại (sai user/pass hoặc hết hạn)")
		}
	} else if gResp[1] != 0 {
		return fmt.Errorf("SOCKS5 phương thức xác thực không hỗ trợ (%d)", gResp[1])
	}

	req := make([]byte, 0, 32)
	req = append(req, 5, 1, 0)
	if ip := net.ParseIP(targetHost); ip != nil {
		if v4 := ip.To4(); v4 != nil {
			req = append(req, 1)
			req = append(req, v4...)
		} else {
			req = append(req, 4)
			req = append(req, ip.To16()...)
		}
	} else {
		hb := []byte(targetHost)
		req = append(req, 3, byte(len(hb)))
		req = append(req, hb...)
	}
	var portBuf [2]byte
	binary.BigEndian.PutUint16(portBuf[:], uint16(targetPort))
	req = append(req, portBuf[:]...)
	if _, err := conn.Write(req); err != nil {
		return fmt.Errorf("SOCKS5 CONNECT gửi lỗi: %v", err)
	}

	var hdr [4]byte
	if _, err := io.ReadFull(conn, hdr[:]); err != nil || hdr[0] != 5 {
		return errors.New("SOCKS5 CONNECT phản hồi không hợp lệ")
	}
	if hdr[1] != 0 {
		return fmt.Errorf("SOCKS5 CONNECT bị từ chối (REP=%d)", hdr[1])
	}
	var remain int
	switch hdr[3] {
	case 1:
		remain = 6
	case 4:
		remain = 18
	case 3:
		var dlen [1]byte
		if _, err := io.ReadFull(conn, dlen[:]); err != nil {
			return errors.New("SOCKS5 thiếu độ dài tên miền BND.ADDR")
		}
		remain = int(dlen[0]) + 2
	default:
		return fmt.Errorf("SOCKS5 ATYP không hợp lệ (%d)", hdr[3])
	}
	tail := make([]byte, remain)
	if _, err := io.ReadFull(conn, tail); err != nil {
		return errors.New("SOCKS5 BND.ADDR bị cắt ngắn")
	}
	return nil
}
