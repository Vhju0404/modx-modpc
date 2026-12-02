// File hexcodec.go mã hóa/giải mã chuỗi UTF-8 sang HEX chữ hoa cho tham số ModX_Game.exe và Socket TCP.
// Hàm chính: EncodeUTF8Hex, DecodeUTF8Hex.
package crypto

import (
	"encoding/hex"
	"fmt"
	"strings"
)

// EncodeUTF8Hex chuyển chuỗi UTF-8 thành chuỗi HEX viết hoa (tương đương byte.ToString("X2") trong C#).
func EncodeUTF8Hex(text string) string {
	return strings.ToUpper(hex.EncodeToString([]byte(text)))
}

// DecodeUTF8Hex giải mã chuỗi HEX thành chuỗi UTF-8 gốc.
func DecodeUTF8Hex(hexStr string) (string, error) {
	clean := strings.TrimSpace(hexStr)
	raw, err := hex.DecodeString(clean)
	if err != nil {
		return "", fmt.Errorf("chuỗi HEX không hợp lệ: %w", err)
	}
	return string(raw), nil
}
