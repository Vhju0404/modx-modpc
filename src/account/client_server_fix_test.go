// File client_server_fix_test.go khóa hồi quy 3 nhóm sửa trên Unity Client:
// 1. Tối ưu kết nối server (FreshDnsResolver + ServerDirectoryHelper 22 SV + Session_ME2 fail-closed + HkLoginCoroutine cmd=122)
// 2. AutoBossModule cho phép nhập danh sách boss dài (maxLength >= 500, không bị chặn ở 12 ký tự)
// 3. Panel Ký gửi hiển thị đúng Trang (currPage+1)/maxPage (intArray_lzp+1 / intArray_lzo)
package account

import (
	"os"
	"path/filepath"
	"strings"
	"testing"
)

func readClientCS(t *testing.T, name string) string {
	t.Helper()
	p := filepath.Join("..", "..", "client_unity", "Assets", "Scripts", "Assembly-CSharp", name)
	raw, err := os.ReadFile(p)
	if err != nil {
		t.Fatalf("không đọc được %s: %v", p, err)
	}
	return string(raw)
}

func TestAutoBossListFieldsAllowLongText(t *testing.T) {
	src := readClientCS(t, "AutoBossModule.cs")
	if strings.Contains(src, "row3.maxLength = 12;") || strings.Contains(src, "row4.maxLength = 12;") {
		t.Fatal("AutoBossModule vẫn giới hạn D/S Boss Loại Trừ / Lựa Chọn ở 12 ký tự")
	}
	if !strings.Contains(src, "row3.maxLength = 500;") || !strings.Contains(src, "row4.maxLength = 500;") {
		t.Fatal("AutoBossModule phải đặt row3.maxLength = 500 và row4.maxLength = 500")
	}
}

func TestPanelKiGuiPageFormatCurrOverMax(t *testing.T) {
	src := readClientCS(t, "Panel.cs")
	if strings.Contains(src, "int num = intArray_lzo[currentTabIndex] + 1;") {
		t.Fatal("Panel.cs vẫn bị ngược Trang (maxPage+1)/currPage")
	}
	if strings.Count(src, "int num = intArray_lzp[currentTabIndex] + 1;") < 2 {
		t.Fatal("Panel.cs thiếu hiển thị Trang currPage+1 ở cả 2 nhánh Ký gửi (chưa chọn & đã chọn món)")
	}
	if strings.Count(src, "arr[4] = intArray_lzo[currentTabIndex].ToString();") < 2 {
		t.Fatal("Panel.cs thiếu hiển thị tổng số trang maxPage (intArray_lzo) ở cả 2 nhánh Ký gửi")
	}
}

func TestServerConnectFreshDnsAndDirectoryContract(t *testing.T) {
	dns := readClientCS(t, "FreshDnsResolver.cs")
	for _, want := range []string{"1.1.1.1", "8.8.8.8", "ResolveFresh", "ResolveTargetForProxy", "Invalidate"} {
		if !strings.Contains(dns, want) {
			t.Fatalf("FreshDnsResolver.cs thiếu %q", want)
		}
	}

	dir := readClientCS(t, "ServerDirectoryHelper.cs")
	for _, want := range []string{"Super 3:dragonsuper3.teamobi.com:17001", "Vũ trụ 7:dragon7.teamobi.com:14445", "NormalizeServerHost", "EnableTcpKeepAlive"} {
		if !strings.Contains(dir, want) {
			t.Fatalf("ServerDirectoryHelper.cs thiếu %q", want)
		}
	}

	conn := readClientCS(t, "MobileTcpConnector.cs")
	if !strings.Contains(conn, "FreshDnsResolver.ResolveFresh") || !strings.Contains(conn, "FreshDnsResolver.Invalidate") {
		t.Fatal("MobileTcpConnector.cs chưa nối FreshDnsResolver")
	}

	s5 := readClientCS(t, "Socks5Session.cs")
	if !strings.Contains(s5, "FreshDnsResolver.ResolveTargetForProxy") || !strings.Contains(s5, "FreshDnsResolver.Invalidate") {
		t.Fatal("Socks5Session.cs chưa phân giải IPv4 tươi cho Proxy hoặc chưa xóa cache khi lỗi")
	}

	s2 := readClientCS(t, "Session_ME2.cs")
	if !strings.Contains(s2, "ProxyTunnelHelper.ConnectViaProxy") || !strings.Contains(s2, "FreshDnsResolver.ResolveTargetForProxy") {
		t.Fatal("Session_ME2.cs chưa đi qua Proxy fail-closed + Fresh DNS")
	}

	login := readClientCS(t, "HkLoginCoroutine.cs")
	if !strings.Contains(login, "LoginScr.timeLogin > 0") {
		t.Fatal("HkLoginCoroutine.cs chưa giữ socket khi đang đếm ngược cmd=122 (LoginScr.timeLogin)")
	}
}
