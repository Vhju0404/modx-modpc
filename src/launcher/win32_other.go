//go:build !windows

// File win32_other.go trả lỗi rõ ràng trên hệ điều hành không phải Windows.
package launcher

import "errors"

// Rect biểu diễn tọa độ khung cửa sổ.
type Rect struct {
	Left, Top, Right, Bottom int32
}

func FindWindowByTitle(_ string) uintptr            { return 0 }
func FindWindowByPID(_ uint32) uintptr              { return 0 }
func SetWindowTitle(_ uintptr, _ string) bool       { return false }
func GetWindowRect(_ uintptr) (Rect, bool)          { return Rect{}, false }
func MoveWindowRect(_ uintptr, _, _, _, _ int) bool { return false }
func IsWindowVisible(_ uintptr) bool                { return false }
func IsGameProcessAlive(_ uint32) bool              { return false }
func ScreenBounds() (int, int)                      { return 1920, 1080 }

func FindGameWindows(_ string) ([]uintptr, error) {
	return nil, errors.New("Chưa hỗ trợ quản lý cửa sổ game trên hệ điều hành này")
}
