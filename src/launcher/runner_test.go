// File runner_test.go kiểm thử chống mở trùng theo activePIDs (V3) và hủy mở dàn giữa chừng (V5).
package launcher

import (
	"context"
	"os"
	"os/exec"
	"path/filepath"
	"testing"
	"time"

	"modx/hteam-modpc/src/chung"
	"modx/hteam-modpc/src/crypto"
	"modx/hteam-modpc/src/storage"
)

func TestRunnerHelperProcess(t *testing.T) {
	if os.Getenv("GO_WANT_RUNNER_HELPER") != "1" {
		return
	}
	time.Sleep(300 * time.Millisecond)
	os.Exit(0)
}

func makeTestExeAndRunner(t *testing.T) (*Runner, string) {
	t.Helper()
	tmpDir := t.TempDir()
	exePath := filepath.Join(tmpDir, chung.GameExeName)
	if err := os.WriteFile(exePath, []byte("stub"), 0o644); err != nil {
		t.Fatalf("ghi stub game exe lỗi: %v", err)
	}
	r := NewRunner(exePath, chung.NewLogger())
	return r, exePath
}

func TestRunnerSkipsLiveActivePIDAcrossExeNameOrIDChange(t *testing.T) {
	r, _ := makeTestExeAndRunner(t)
	alive := map[uint32]bool{4242: true}
	r.isAlive = func(pid uint32) bool {
		return alive[pid]
	}

	encPass, err := crypto.EncryptPassword("pw123")
	if err != nil {
		t.Fatalf("EncryptPassword lỗi: %v", err)
	}
	acc := storage.Account{ID: 1, Username: "Hero_NRO", Server: 2, Password: encPass}
	r.setActivePID(accountLaunchKey(acc), 4242)

	// Đổi ID và tiền tố tên cửa sổ (ExeName), tài khoản viết thường vẫn phải khớp đúng tiến trình đang chạy.
	accRenamed := storage.Account{ID: 99, Username: "hero_nro", Server: 2, Password: encPass}
	cfg := storage.DefaultSettings()
	cfg.ExeName = "CustomPrefix_"

	report, err := r.LaunchAccounts([]storage.Account{accRenamed}, cfg)
	if err != nil {
		t.Fatalf("LaunchAccounts lỗi: %v", err)
	}
	if report.Skipped != 1 || report.Launched != 0 || len(report.Errors) != 0 {
		t.Fatalf("phải bỏ qua nick đang có PID sống dù đổi ID/ExeName: %+v", report)
	}

	// Khi PID đã chết, activePIDs phải được dọn và thử khởi chạy lại (gặp lỗi stub exe thay vì skip).
	alive[4242] = false
	report2, err := r.LaunchAccounts([]storage.Account{accRenamed}, cfg)
	if err != nil {
		t.Fatalf("LaunchAccounts lần 2 lỗi: %v", err)
	}
	if report2.Skipped != 0 || len(report2.Errors) != 1 {
		t.Fatalf("khi PID cũ đã chết phải dọn cache và thử mở lại: %+v", report2)
	}
	if got := r.getActivePID(accountLaunchKey(accRenamed)); got != 0 {
		t.Fatalf("PID chết phải bị xóa khỏi activePIDs, còn %d", got)
	}
}

func TestRunnerCancelLaunchAbortsMidBatch(t *testing.T) {
	r, _ := makeTestExeAndRunner(t)
	r.isAlive = func(_ uint32) bool { return true }

	started := make(chan struct{}, 2)
	r.cmdFactory = func(_ string, _ ...string) *exec.Cmd {
		cmd := exec.Command(os.Args[0], "-test.run=^TestRunnerHelperProcess$")
		cmd.Env = append(os.Environ(), "GO_WANT_RUNNER_HELPER=1")
		select {
		case started <- struct{}{}:
		default:
		}
		return cmd
	}

	encPass, err := crypto.EncryptPassword("pw123")
	if err != nil {
		t.Fatalf("EncryptPassword lỗi: %v", err)
	}

	// Pre-cancelled context trả về Cancelled=true ngay lập tức.
	preCtx, preCancel := context.WithCancel(context.Background())
	preCancel()
	accs := []storage.Account{
		{ID: 1, Username: "u1", Server: 1, Password: encPass},
		{ID: 2, Username: "u2", Server: 1, Password: encPass},
		{ID: 3, Username: "u3", Server: 1, Password: encPass},
	}
	cfg := storage.DefaultSettings()
	repPre, err := r.LaunchAccountsContext(preCtx, accs, cfg)
	if err != nil || !repPre.Cancelled || repPre.Launched != 0 {
		t.Fatalf("LaunchAccountsContext với ctx đã hủy sai: rep=%+v err=%v", repPre, err)
	}

	// Hủy giữa chừng bằng CancelLaunch() khi đang chờ mở cửa sổ tài khoản đầu tiên.
	doneCh := make(chan LaunchReport, 1)
	go func() {
		rep, lErr := r.LaunchAccountsContext(context.Background(), accs, cfg)
		if lErr != nil {
			t.Errorf("LaunchAccountsContext lỗi: %v", lErr)
		}
		doneCh <- rep
	}()

	select {
	case <-started:
	case <-time.After(2 * time.Second):
		t.Fatal("không thấy helper process khởi chạy")
	}

	if !r.CancelLaunch() {
		t.Fatal("CancelLaunch() khi đang chạy phải trả về true")
	}

	select {
	case rep := <-doneCh:
		if !rep.Cancelled {
			t.Fatalf("report.Cancelled phải là true sau CancelLaunch(): %+v", rep)
		}
		if rep.Launched > 1 {
			t.Fatalf("hủy giữa chừng không được mở tiếp các tài khoản sau: %+v", rep)
		}
	case <-time.After(2 * time.Second):
		t.Fatal("LaunchAccountsContext không thoát kịp sau CancelLaunch()")
	}

	if r.IsBusy() {
		t.Fatal("IsBusy() phải về false sau khi hủy")
	}
	if r.CancelLaunch() {
		t.Fatal("CancelLaunch() khi không chạy phải trả về false")
	}

	// Chờ helper process thoát hẳn để c.Wait() dọn activePIDs và giải phóng thư mục TempDir trên Windows.
	deadline := time.Now().Add(2 * time.Second)
	for time.Now().Before(deadline) && r.getActivePID(accountLaunchKey(accs[0])) != 0 {
		time.Sleep(15 * time.Millisecond)
	}
	if pid := r.getActivePID(accountLaunchKey(accs[0])); pid != 0 {
		t.Fatalf("activePIDs chưa được dọn sau khi tiến trình con thoát: %d", pid)
	}
}
