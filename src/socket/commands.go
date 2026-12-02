// File commands.go định nghĩa danh mục 20 vật phẩm nhanh (khớp đúng icon & lệnh)
// và lưu/đọc lịch sử mã lệnh tay tại Data\history_code.ini.
// Hàm chính: QuickItems, LoadHistory, AppendHistory, ReadPortFile, WritePortFile.
package socket

import (
	"os"
	"path/filepath"
	"strconv"
	"strings"

	"modx/hteam-modpc/src/chung"
)

// QuickItem mô tả 1 nút vật phẩm nhanh trên bảng Điều khiển Socket.
type QuickItem struct {
	ID      string `json:"id"`
	Label   string `json:"label"`
	Command string `json:"command"`
	Icon    string `json:"icon"`
	Row     int    `json:"row"`
}

// QuickItems trả về đủ 20 nút vật phẩm/cờ/hợp thể/GLT theo đúng thứ tự chuẩn.
func QuickItems() []QuickItem {
	return []QuickItem{
		// Hàng 1
		{ID: "cn", Label: "Cuồng nộ (381)", Command: "item 381", Icon: "2754.png", Row: 1},
		{ID: "bh", Label: "Bổ huyết (382)", Command: "item 382", Icon: "2755.png", Row: 1},
		{ID: "bk", Label: "Bổ khí (383)", Command: "item 383", Icon: "2756.png", Row: 1},
		{ID: "gx", Label: "Giáp xên (384)", Command: "item 384", Icon: "2757.png", Row: 1},
		{ID: "ad", Label: "Ẩn danh (385)", Command: "item 385", Icon: "2760.png", Row: 1},
		{ID: "food", Label: "Thức ăn", Command: "item_food", Icon: "6328.png", Row: 1},
		{ID: "cold", Label: "Kháng lạnh", Command: "item_cold", Icon: "10851.png", Row: 1},
		{ID: "normal", Label: "Vật phẩm thường", Command: "item_normal", Icon: "11249.png", Row: 1},
		// Hàng 2
		{ID: "cnsc", Label: "Cuồng nộ siêu cấp (1150)", Command: "item 1150", Icon: "10716.png", Row: 2},
		{ID: "bhsc", Label: "Bổ huyết siêu cấp (1152)", Command: "item 1152", Icon: "10714.png", Row: 2},
		{ID: "bksc", Label: "Bổ khí siêu cấp (1151)", Command: "item 1151", Icon: "10715.png", Row: 2},
		{ID: "gxsc", Label: "Giáp xên siêu cấp (1153)", Command: "item 1153", Icon: "10712.png", Row: 2},
		{ID: "adsc", Label: "Ẩn danh siêu cấp (1154)", Command: "item 1154", Icon: "10717.png", Row: 2},
		{ID: "i882", Label: "Vật phẩm 882", Command: "item 882", Icon: "8062.png", Row: 2},
		{ID: "unfusion", Label: "Tách hợp thể", Command: "unfusion", Icon: "8618.png", Row: 2},
		{ID: "fusion", Label: "Hợp thể", Command: "fusion", Icon: "7993.png", Row: 2},
		// Hàng 3
		{ID: "flag0", Label: "Tắt cờ (flag 0)", Command: "flag 0", Icon: "2761.png", Row: 3},
		{ID: "flag8", Label: "Bật cờ đen (flag 8)", Command: "flag 8", Icon: "9065.png", Row: 3},
		{ID: "macglt", Label: "Mặc Giáp Luyện Tập", Command: "macglt", Icon: "4432.png", Row: 3},
		{ID: "thaoglt", Label: "Tháo Giáp Luyện Tập", Command: "thaoglt", Icon: "4431.png", Row: 3},
	}
}

// ReadPortFile đọc cổng TCP từ Data\port.ini, trả về mặc định 20177 nếu chưa có hoặc sai định dạng.
func ReadPortFile(portFile string) int {
	if envPort := strings.TrimSpace(os.Getenv("MODX_SOCKET_PORT")); envPort != "" {
		if p, err := strconv.Atoi(envPort); err == nil && p > 0 && p <= 65535 {
			return p
		}
	}
	raw, err := os.ReadFile(portFile)
	if err != nil {
		return chung.DefaultSocketPort
	}
	p, err := strconv.Atoi(strings.TrimSpace(string(raw)))
	if err != nil || p <= 0 || p > 65535 {
		return chung.DefaultSocketPort
	}
	return p
}

// WritePortFile ghi cổng TCP vào Data\port.ini.
func WritePortFile(portFile string, port int) error {
	if err := os.MkdirAll(filepath.Dir(portFile), 0o755); err != nil {
		return err
	}
	return os.WriteFile(portFile, []byte(strconv.Itoa(port)), 0o644)
}

// LoadHistory đọc danh sách lệnh cũ từ Data\history_code.ini.
func LoadHistory(historyFile string) []string {
	raw, err := os.ReadFile(historyFile)
	if err != nil {
		return []string{}
	}
	lines := strings.Split(strings.ReplaceAll(string(raw), "\r\n", "\n"), "\n")
	out := make([]string, 0, len(lines))
	for _, l := range lines {
		if t := strings.TrimSpace(l); t != "" {
			out = append(out, t)
		}
	}
	return out
}

// SaveHistory ghi danh sách lệnh (tối đa 100 dòng cuối) vào Data\history_code.ini.
func SaveHistory(historyFile string, items []string) error {
	if err := os.MkdirAll(filepath.Dir(historyFile), 0o755); err != nil {
		return err
	}
	if len(items) > 100 {
		items = items[len(items)-100:]
	}
	return os.WriteFile(historyFile, []byte(strings.Join(items, "\n")), 0o644)
}
