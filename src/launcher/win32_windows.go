//go:build windows

// File win32_windows.go gọi trực tiếp user32.dll & kernel32.dll (thuần Go, không cần CGO)
// để tìm theo PID/tiêu đề, kiểm tra tiến trình còn sống, đổi tiêu đề và sắp xếp các cửa sổ ModX_Game theo lưới 192×208.
// Hàm chính: FindWindowByTitle, FindWindowByPID, IsGameProcessAlive, SetWindowTitle, GetWindowRect, MoveWindowRect, ScreenBounds, FindGameWindows.
package launcher

import (
	"path/filepath"
	"strings"
	"sync"
	"syscall"
	"unsafe"

	"modx/hteam-modpc/src/chung"
)

const (
	smCXScreen     = 0
	smCYScreen     = 1
	th32csSnapProc = 0x00000002
	maxPathUTF16   = 260
)

// Rect tương ứng cấu trúc Win32 RECT.
type Rect struct {
	Left, Top, Right, Bottom int32
}

type processEntry32W struct {
	Size            uint32
	Usage           uint32
	ProcessID       uint32
	DefaultHeapID   uintptr
	ModuleID        uint32
	Threads         uint32
	ParentProcessID uint32
	PriClassBase    int32
	Flags           uint32
	ExeFile         [maxPathUTF16]uint16
}

var (
	modUser32              = syscall.NewLazyDLL("user32.dll")
	procFindWindowW        = modUser32.NewProc("FindWindowW")
	procSetWindowTextW     = modUser32.NewProc("SetWindowTextW")
	procGetWindowRect      = modUser32.NewProc("GetWindowRect")
	procMoveWindow         = modUser32.NewProc("MoveWindow")
	procIsWindowVisible    = modUser32.NewProc("IsWindowVisible")
	procGetSystemMetrics   = modUser32.NewProc("GetSystemMetrics")
	procEnumWindows        = modUser32.NewProc("EnumWindows")
	procGetWindowThreadPID = modUser32.NewProc("GetWindowThreadProcessId")

	modKernel32              = syscall.NewLazyDLL("kernel32.dll")
	procCreateToolhelp32Snap = modKernel32.NewProc("CreateToolhelp32Snapshot")
	procProcess32FirstW      = modKernel32.NewProc("Process32FirstW")
	procProcess32NextW       = modKernel32.NewProc("Process32NextW")
	procCloseHandle          = modKernel32.NewProc("CloseHandle")
)

// FindWindowByTitle tìm handle (HWND) cửa sổ theo tiêu đề chính xác.
func FindWindowByTitle(title string) uintptr {
	ptr, err := syscall.UTF16PtrFromString(title)
	if err != nil {
		return 0
	}
	hwnd, _, _ := procFindWindowW.Call(0, uintptr(unsafe.Pointer(ptr)))
	return hwnd
}

// SetWindowTitle đổi tiêu đề của cửa sổ có handle hwnd.
func SetWindowTitle(hwnd uintptr, title string) bool {
	ptr, err := syscall.UTF16PtrFromString(title)
	if err != nil {
		return false
	}
	r1, _, _ := procSetWindowTextW.Call(hwnd, uintptr(unsafe.Pointer(ptr)))
	return r1 != 0
}

// GetWindowRect lấy tọa độ khung chữ nhật của cửa sổ.
func GetWindowRect(hwnd uintptr) (Rect, bool) {
	var rc Rect
	r1, _, _ := procGetWindowRect.Call(hwnd, uintptr(unsafe.Pointer(&rc)))
	return rc, r1 != 0
}

// MoveWindowRect di chuyển và giữ kích thước cửa sổ tại (x, y, width, height).
func MoveWindowRect(hwnd uintptr, x, y, width, height int) bool {
	r1, _, _ := procMoveWindow.Call(
		hwnd, uintptr(x), uintptr(y), uintptr(width), uintptr(height), 1,
	)
	return r1 != 0
}

// IsWindowVisible kiểm tra cửa sổ có đang hiển thị hay không.
func IsWindowVisible(hwnd uintptr) bool {
	r1, _, _ := procIsWindowVisible.Call(hwnd)
	return r1 != 0
}

// ScreenBounds trả về kích thước màn hình chính (width, height).
func ScreenBounds() (int, int) {
	w, _, _ := procGetSystemMetrics.Call(smCXScreen)
	h, _, _ := procGetSystemMetrics.Call(smCYScreen)
	return int(w), int(h)
}

var (
	enumMu     sync.Mutex
	enumOnce   sync.Once
	enumCB     uintptr
	enumTarget map[uint32]bool
	enumSeen   map[uint32]bool
	enumResult []uintptr
)

// getEnumWindowsCallback chỉ cấp phát đúng 1 slot syscall.NewCallback duy nhất suốt vòng đời tiến trình,
// tránh rò rỉ bảng callback cố định (~2000 slot) của Go trên Windows.
func getEnumWindowsCallback() uintptr {
	enumOnce.Do(func() {
		enumCB = syscall.NewCallback(func(hwnd uintptr, _ uintptr) uintptr {
			if !IsWindowVisible(hwnd) {
				return 1
			}
			var pid uint32
			procGetWindowThreadPID.Call(hwnd, uintptr(unsafe.Pointer(&pid)))
			if !enumTarget[pid] || enumSeen[pid] {
				return 1
			}
			rc, ok := GetWindowRect(hwnd)
			if !ok || (rc.Right-rc.Left) < 80 || (rc.Bottom-rc.Top) < 80 {
				return 1
			}
			enumSeen[pid] = true
			enumResult = append(enumResult, hwnd)
			return 1
		})
	})
	return enumCB
}

func enumVisibleWindowsForPIDs(pids map[uint32]bool) []uintptr {
	if len(pids) == 0 {
		return nil
	}
	enumMu.Lock()
	defer func() {
		enumTarget = nil
		enumSeen = nil
		enumResult = nil
		enumMu.Unlock()
	}()

	enumTarget = pids
	enumSeen = make(map[uint32]bool, len(pids))
	enumResult = nil
	procEnumWindows.Call(getEnumWindowsCallback(), 0)

	if len(enumResult) == 0 {
		return nil
	}
	out := make([]uintptr, len(enumResult))
	copy(out, enumResult)
	return out
}

// FindWindowByPID tìm HWND cửa sổ hiển thị thuộc đúng tiến trình pid.
func FindWindowByPID(pid uint32) uintptr {
	if pid == 0 {
		return 0
	}
	handles := enumVisibleWindowsForPIDs(map[uint32]bool{pid: true})
	if len(handles) == 0 {
		return 0
	}
	return handles[0]
}

// FindGameWindows trả về danh sách các HWND hiển thị thuộc tiến trình tên processBase (vd "ModX_Game").
func FindGameWindows(processBase string) ([]uintptr, error) {
	pids, err := findPIDsByName(processBase)
	if err != nil || len(pids) == 0 {
		return nil, err
	}
	return enumVisibleWindowsForPIDs(pids), nil
}

// IsGameProcessAlive kiểm tra tiến trình ModX_Game có PID tương ứng còn đang chạy hay không.
func IsGameProcessAlive(pid uint32) bool {
	if pid == 0 {
		return false
	}
	pids, err := findPIDsByName(chung.GameProcessName)
	if err != nil {
		return false
	}
	return pids[pid]
}

func findPIDsByName(processBase string) (map[uint32]bool, error) {
	snap, _, callErr := procCreateToolhelp32Snap.Call(th32csSnapProc, 0)
	if snap == 0 || snap == ^uintptr(0) {
		return nil, callErr
	}
	defer procCloseHandle.Call(snap)

	var entry processEntry32W
	entry.Size = uint32(unsafe.Sizeof(entry))
	r1, _, _ := procProcess32FirstW.Call(snap, uintptr(unsafe.Pointer(&entry)))
	if r1 == 0 {
		return nil, nil
	}

	target := strings.ToLower(strings.TrimSuffix(processBase, ".exe"))
	pids := make(map[uint32]bool)
	for {
		exeName := syscall.UTF16ToString(entry.ExeFile[:])
		base := strings.ToLower(strings.TrimSuffix(filepath.Base(exeName), ".exe"))
		if base == target {
			pids[entry.ProcessID] = true
		}
		next, _, _ := procProcess32NextW.Call(snap, uintptr(unsafe.Pointer(&entry)))
		if next == 0 {
			break
		}
	}
	return pids, nil
}
