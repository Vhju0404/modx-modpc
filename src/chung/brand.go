// Package chung chứa hằng số thương hiệu MOD X · H TEAM, đường dẫn dữ liệu và logger dùng chung.
// File brand.go định nghĩa toàn bộ thông tin nhận diện thương hiệu MOD X · H TEAM (Mod PC)
// hoàn toàn mở, miễn phí 100%, không dùng bất kỳ cơ chế kiểm tra key hay bản quyền nào.
package chung

const (
	AppName             = "MOD X · H TEAM — Mod PC"
	AppVersion          = "2.0.0"
	WindowTitle         = "MOD X · H TEAM — Mod PC (Ngọc Rồng Online)"
	DefaultWindowPrefix = "ModX_"

	TeamName   = "H TEAM"
	AppEdition = "MOD X · H TEAM · Open Source (Free 100%)"

	// Tên tệp thực thi & tiến trình game Ngọc Rồng Online (Unity Mono open-source).
	GameExeName          = "ModX_Game.exe"
	GameProcessName      = "ModX_Game"
	ClientDataVersion    = "0.2.8"
	DefaultUnlockPayload = "MOD X - H TEAM|-1|2099"

	// Cấu hình mạng mặc định & liên kết kho mã nguồn chính thức trên GitHub.
	DefaultSocketPort = 20177
	DefaultLocalAddr  = "127.0.0.1:20177"
	DefaultNgrokAddr  = "0.tcp.ap.ngrok.io:20177"
	DefaultUpdateURL  = "https://github.com/Vhju0404/modx-modpc/releases/latest/download/ModX_HTeam_ModPC.zip"

	// Liên kết kho mã nguồn & hỗ trợ chính thức MOD X · H TEAM.
	BrandWebsite    = "https://github.com/Vhju0404/modx-modpc"
	BrandGuideURL   = "https://github.com/Vhju0404/modx-modpc#readme"
	BrandSupportURL = "https://github.com/Vhju0404/modx-modpc/issues"
)

// BrandInfo chứa thông tin hiển thị cho giao diện người dùng.
type BrandInfo struct {
	AppName    string `json:"appName"`
	Version    string `json:"version"`
	TeamName   string `json:"teamName"`
	Edition    string `json:"edition"`
	Website    string `json:"website"`
	GuideURL   string `json:"guideUrl"`
	SupportURL string `json:"supportUrl"`
}

// GetBrandInfo trả về bộ thông tin thương hiệu MOD X · H TEAM chuẩn.
func GetBrandInfo() BrandInfo {
	return BrandInfo{
		AppName:    AppName,
		Version:    AppVersion,
		TeamName:   TeamName,
		Edition:    AppEdition,
		Website:    BrandWebsite,
		GuideURL:   BrandGuideURL,
		SupportURL: BrandSupportURL,
	}
}
