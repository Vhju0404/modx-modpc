package account

import (
	"bufio"
	"context"
	"encoding/base64"
	"fmt"
	"io"
	"net"
	"strings"
	"testing"
	"time"
)

func TestStickyProxyHelpersAndCompactLabel(t *testing.T) {
	raw := "socks5://demoUser-country-VN-time-1000-session-ab123cd4:demoPass99@proxy.example.com:9696"
	if !HasStickySession(raw) {
		t.Fatalf("kỳ vọng nhận diện được sticky -session-")
	}
	if tag := ExtractStickyTag(raw); tag != "s:ab123" {
		t.Fatalf("ExtractStickyTag sai: got=%q want=%q", tag, "s:ab123")
	}
	compact := FormatCompactProxy(raw)
	wantCompact := "SOCKS5 · proxy.example.com:9696 [s:ab123]"
	if compact != wantCompact {
		t.Fatalf("FormatCompactProxy sai: got=%q want=%q", compact, wantCompact)
	}
	if strings.Contains(compact, "demoPass99") || strings.Contains(compact, "demoUser") {
		t.Fatalf("FormatCompactProxy không được lộ user/pass: %q", compact)
	}

	next, rotated, err := RotateStickyProxy(raw)
	if err != nil || !rotated {
		t.Fatalf("RotateStickyProxy thất bại: rotated=%v err=%v", rotated, err)
	}
	if next == NormalizeProxyLine(raw) {
		t.Fatalf("RotateStickyProxy phải sinh session mới khác cũ: %q", next)
	}
	if !strings.HasPrefix(next, "socks5:proxy.example.com:9696:demoUser-country-VN-time-1000-session-") {
		t.Fatalf("RotateStickyProxy làm hỏng tiền tố user: %q", next)
	}
	if !strings.HasSuffix(next, ":demoPass99") {
		t.Fatalf("RotateStickyProxy làm hỏng pass: %q", next)
	}

	staticRaw := "http:1.2.3.4:8080:user1:pass1"
	if HasStickySession(staticRaw) {
		t.Fatalf("proxy tĩnh không được báo sticky")
	}
	same, rot2, err := RotateStickyProxy(staticRaw)
	if err != nil || rot2 || same != staticRaw {
		t.Fatalf("proxy tĩnh phải giữ nguyên: same=%q rot=%v err=%v", same, rot2, err)
	}
}

func TestCheckProxyLinesLoopbackSocks5AndHTTP(t *testing.T) {
	// 1. Dựng mock SOCKS5 loopback trả IP echo "203.0.113.42"
	s5Ln, err := net.Listen("tcp", "127.0.0.1:0")
	if err != nil {
		t.Fatal(err)
	}
	defer s5Ln.Close()
	go func() {
		for {
			c, err := s5Ln.Accept()
			if err != nil {
				return
			}
			go serveFakeSocks5Echo(c, "u1", "p1", "203.0.113.42")
		}
	}()

	// 2. Dựng mock HTTP CONNECT loopback trả IP echo "198.51.100.77"
	httpLn, err := net.Listen("tcp", "127.0.0.1:0")
	if err != nil {
		t.Fatal(err)
	}
	defer httpLn.Close()
	go func() {
		for {
			c, err := httpLn.Accept()
			if err != nil {
				return
			}
			go serveFakeHTTPConnectEcho(c, "hu", "hp", "198.51.100.77")
		}
	}()

	s5Addr := s5Ln.Addr().(*net.TCPAddr)
	httpAddr := httpLn.Addr().(*net.TCPAddr)
	raw := strings.Join([]string{
		fmt.Sprintf("socks5://u1:p1@127.0.0.1:%d", s5Addr.Port),
		fmt.Sprintf("http://hu:hp@127.0.0.1:%d", httpAddr.Port),
		fmt.Sprintf("socks5://u1:wrongpass@127.0.0.1:%d", s5Addr.Port),
		"bad_proxy_line",
	}, "\n")

	ctx, cancel := context.WithTimeout(context.Background(), 5*time.Second)
	defer cancel()
	res := CheckProxyLines(ctx, raw)
	if len(res) != 4 {
		t.Fatalf("kỳ vọng 4 kết quả, nhận %d", len(res))
	}
	if !res[0].Alive || res[0].ExitIP != "203.0.113.42" {
		t.Fatalf("SOCKS5 loopback phải LIVE 203.0.113.42: %+v", res[0])
	}
	if !res[1].Alive || res[1].ExitIP != "198.51.100.77" {
		t.Fatalf("HTTP CONNECT loopback phải LIVE 198.51.100.77: %+v", res[1])
	}
	if res[2].Alive {
		t.Fatalf("SOCKS5 sai pass phải DIE: %+v", res[2])
	}
	if res[3].Alive || res[3].Error == "" {
		t.Fatalf("dòng lỗi định dạng phải DIE có mô tả lỗi: %+v", res[3])
	}
}

func serveFakeSocks5Echo(c net.Conn, wantUser, wantPass, echoIP string) {
	defer c.Close()
	_ = c.SetDeadline(time.Now().Add(3 * time.Second))
	var hdr [2]byte
	if _, err := io.ReadFull(c, hdr[:]); err != nil || hdr[0] != 5 {
		return
	}
	methods := make([]byte, hdr[1])
	if _, err := io.ReadFull(c, methods); err != nil {
		return
	}
	_, _ = c.Write([]byte{5, 2})
	var ah [2]byte
	if _, err := io.ReadFull(c, ah[:]); err != nil || ah[0] != 1 {
		return
	}
	ub := make([]byte, ah[1])
	if _, err := io.ReadFull(c, ub); err != nil {
		return
	}
	var pl [1]byte
	if _, err := io.ReadFull(c, pl[:]); err != nil {
		return
	}
	pb := make([]byte, pl[0])
	if _, err := io.ReadFull(c, pb); err != nil {
		return
	}
	if string(ub) != wantUser || string(pb) != wantPass {
		_, _ = c.Write([]byte{1, 1})
		return
	}
	_, _ = c.Write([]byte{1, 0})
	var req [4]byte
	if _, err := io.ReadFull(c, req[:]); err != nil || req[0] != 5 {
		return
	}
	switch req[3] {
	case 1:
		_, _ = io.CopyN(io.Discard, c, 6)
	case 3:
		var dl [1]byte
		_, _ = io.ReadFull(c, dl[:])
		_, _ = io.CopyN(io.Discard, c, int64(dl[0])+2)
	case 4:
		_, _ = io.CopyN(io.Discard, c, 18)
	}
	_, _ = c.Write([]byte{5, 0, 0, 1, 127, 0, 0, 1, 0, 80})
	br := bufio.NewReader(c)
	for {
		line, err := br.ReadString('\n')
		if err != nil || line == "\r\n" {
			break
		}
	}
	_, _ = fmt.Fprintf(c, "HTTP/1.1 200 OK\r\nContent-Length: %d\r\nConnection: close\r\n\r\n%s", len(echoIP), echoIP)
}

func serveFakeHTTPConnectEcho(c net.Conn, wantUser, wantPass, echoIP string) {
	defer c.Close()
	_ = c.SetDeadline(time.Now().Add(3 * time.Second))
	br := bufio.NewReader(c)
	wantAuth := "Basic " + base64.StdEncoding.EncodeToString([]byte(wantUser+":"+wantPass))
	gotAuth := ""
	for {
		line, err := br.ReadString('\n')
		if err != nil {
			return
		}
		if strings.HasPrefix(strings.ToLower(line), "proxy-authorization:") {
			gotAuth = strings.TrimSpace(line[len("proxy-authorization:"):])
		}
		if line == "\r\n" || line == "\n" {
			break
		}
	}
	if gotAuth != wantAuth {
		_, _ = c.Write([]byte("HTTP/1.1 407 Proxy Auth Required\r\n\r\n"))
		return
	}
	_, _ = c.Write([]byte("HTTP/1.1 200 Connection Established\r\n\r\n"))
	for {
		line, err := br.ReadString('\n')
		if err != nil || line == "\r\n" {
			break
		}
	}
	_, _ = fmt.Fprintf(c, "HTTP/1.1 200 OK\r\nContent-Length: %d\r\nConnection: close\r\n\r\n%s", len(echoIP), echoIP)
}
