// File paths.go quản lý đường dẫn thư mục chạy, thư mục Data/ và các tệp cấu hình.
// Hàm chính: ResolvePaths, DefaultBaseDir, EnsureDataDir.
// Giữ cấu trúc Data\app.data, Data\port.ini, Data\history_code.ini, Data\update.ini.
package chung

import (
	"os"
	"path/filepath"
	"strings"
)

// AppPaths gom toàn bộ đường dẫn tệp dữ liệu của ứng dụng.
type AppPaths struct {
	BaseDir     string
	DataDir     string
	DBPath      string
	PortFile    string
	HistoryFile string
	UpdateFile  string
	GameExePath string
}

// DefaultBaseDir lấy thư mục chứa file thực thi (hoặc thư mục làm việc hiện tại khi chạy dev).
func DefaultBaseDir() string {
	exePath, err := os.Executable()
	if err == nil {
		exeDir := filepath.Dir(exePath)
		if !isTempGoBuildDir(exeDir) {
			return exeDir
		}
	}
	cwd, err := os.Getwd()
	if err != nil {
		return "."
	}
	return cwd
}

func isTempGoBuildDir(dir string) bool {
	lower := strings.ToLower(dir)
	return strings.Contains(lower, "go-build") || strings.Contains(lower, "\\temp\\")
}

// ResolvePaths tạo bộ đường dẫn đầy đủ từ thư mục gốc, có hỗ trợ ghi đè bằng biến môi trường.
func ResolvePaths(baseDir string) AppPaths {
	if strings.TrimSpace(baseDir) == "" {
		baseDir = DefaultBaseDir()
	}

	dataDir := filepath.Join(baseDir, "Data")
	if envData := strings.TrimSpace(os.Getenv("MODX_DATA_DIR")); envData != "" {
		if filepath.IsAbs(envData) {
			dataDir = envData
		} else {
			dataDir = filepath.Join(baseDir, envData)
		}
	}

	gameExe := filepath.Join(baseDir, GameExeName)
	if envExe := strings.TrimSpace(os.Getenv("MODX_GAME_EXE")); envExe != "" {
		if filepath.IsAbs(envExe) {
			gameExe = envExe
		} else {
			gameExe = filepath.Join(baseDir, envExe)
		}
	}

	return AppPaths{
		BaseDir:     baseDir,
		DataDir:     dataDir,
		DBPath:      filepath.Join(dataDir, "app.data"),
		PortFile:    filepath.Join(dataDir, "port.ini"),
		HistoryFile: filepath.Join(dataDir, "history_code.ini"),
		UpdateFile:  filepath.Join(dataDir, "update.ini"),
		GameExePath: gameExe,
	}
}

// EnsureDataDir tạo thư mục Data, Data\Rms (lưu dữ liệu tải game của ModX_Game.exe) và Data\Login nếu chưa tồn tại.
func (p AppPaths) EnsureDataDir() error {
	for _, dir := range []string{
		p.DataDir,
		filepath.Join(p.DataDir, "Rms"),
		filepath.Join(p.DataDir, "Login"),
	} {
		if err := os.MkdirAll(dir, 0o755); err != nil {
			return err
		}
	}
	return nil
}
