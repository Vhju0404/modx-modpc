// File main.go là điểm khởi chạy ứng dụng MOD X · H TEAM — Mod PC (Wails v2 + Pure Go).
// Khởi tạo toàn bộ dịch vụ lõi đồng bộ trước khi mở cửa sổ WebView2 để tránh race condition,
// đồng thời hỗ trợ cờ --smoke-check để kịch bản tự kiểm chạy thử file .exe rồi tự thoát.
package main

import (
	"embed"
	"flag"
	"fmt"
	"log"
	"os"
	"strings"

	"github.com/wailsapp/wails/v2"
	"github.com/wailsapp/wails/v2/pkg/options"
	"github.com/wailsapp/wails/v2/pkg/options/assetserver"
	"github.com/wailsapp/wails/v2/pkg/options/windows"

	"modx/hteam-modpc/src/chung"
	"modx/hteam-modpc/src/socket"
)

//go:embed all:frontend
var assets embed.FS

func main() {
	smokeCheck := flag.Bool("smoke-check", false, "khởi tạo thử toàn bộ dịch vụ lõi với dữ liệu tạm rồi thoát")
	smokeOut := flag.String("smoke-out", "", "tệp ghi kết quả smoke-check (dùng khi chạy bản windowsgui)")
	flag.Parse()

	if *smokeCheck {
		if err := runSmokeCheck(*smokeOut); err != nil {
			fmt.Fprintf(os.Stderr, "SMOKE ERROR: %v\n", err)
			os.Exit(1)
		}
		fmt.Println("SMOKE OK: MOD X - H TEAM (Mod PC)")
		return
	}

	app := NewApp(chung.DefaultBaseDir())
	port := socket.ReadPortFile(app.paths.PortFile)
	allowLAN := strings.TrimSpace(os.Getenv("MODX_SOCKET_ALLOW_LAN")) == "1"
	if err := app.initCoreServices(port, allowLAN); err != nil {
		log.Fatalf("Khởi tạo dịch vụ lõi %s thất bại: %v", chung.AppName, err)
	}
	defer app.shutdownCoreServices()

	err := wails.Run(&options.App{
		Title:     chung.WindowTitle,
		Width:     1120,
		Height:    760,
		MinWidth:  920,
		MinHeight: 620,
		AssetServer: &assetserver.Options{
			Assets: assets,
		},
		BackgroundColour: &options.RGBA{R: 15, G: 19, B: 26, A: 1},
		OnStartup:        app.startup,
		OnShutdown:       app.shutdown,
		Bind:             []any{app},
		Windows: &windows.Options{
			WebviewIsTransparent: false,
			WindowIsTranslucent:  false,
			Theme:                windows.Dark,
		},
	})
	if err != nil {
		log.Fatalf("Không thể khởi chạy %s: %v", chung.AppName, err)
	}
}

func runSmokeCheck(outFile string) error {
	if _, err := assets.ReadFile("frontend/index.html"); err != nil {
		return fmt.Errorf("không đọc được frontend/index.html nhúng trong exe: %w", err)
	}
	tmpDir, err := os.MkdirTemp("", "modx_smoke_*")
	if err != nil {
		return err
	}
	defer os.RemoveAll(tmpDir)

	app := NewApp(tmpDir)
	if err := app.initCoreServices(0, false); err != nil {
		return err
	}
	defer app.shutdownCoreServices()

	if _, err := app.ImportBulkAccounts(smokeSampleInput()); err != nil {
		return err
	}
	list, err := app.ListAccounts()
	if err != nil || len(list) != 1 {
		return fmt.Errorf("dữ liệu smoke check không khớp (len=%d, err=%v)", len(list), err)
	}
	if !app.GetSocketStatus().Running {
		return fmt.Errorf("máy chủ Socket chưa khởi động khi smoke check")
	}
	if outFile != "" {
		return os.WriteFile(outFile, []byte("SMOKE OK: MOD X - H TEAM (Mod PC)"), 0o644)
	}
	return nil
}
