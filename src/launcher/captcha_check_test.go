package launcher

import (
	"context"
	"encoding/json"
	"net/http"
	"net/http/httptest"
	"strings"
	"testing"
)

func TestCheckCaptchaKeyValidation(t *testing.T) {
	if got := EffectiveCaptchaURL(""); got != DefaultCaptchaURL {
		t.Fatalf("URL rỗng phải fallback sang %q, nhận %q", DefaultCaptchaURL, got)
	}
	if got := EffectiveCaptchaURL(" http://127.0.0.1:8000/api/solve "); got != "http://127.0.0.1:8000/api/solve" {
		t.Fatalf("URL tùy chỉnh phải giữ nguyên, nhận %q", got)
	}
	res := CheckCaptchaKey(context.Background(), "ftp://example.com/api", "ab_123")
	if res.Alive || res.Status != "error" {
		t.Fatalf("scheme không hợp lệ phải trả error: %+v", res)
	}
}

func TestCheckCaptchaKeyViaKeyInfo(t *testing.T) {
	srv := httptest.NewServer(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		w.Header().Set("Content-Type", "application/json")
		switch r.URL.Path {
		case "/api/health":
			_ = json.NewEncoder(w).Encode(map[string]any{
				"ok": true, "ready": true, "require_key": false, "api_key_required": false,
			})
		case "/api/key-info":
			k := r.URL.Query().Get("key")
			switch k {
			case "ab_live":
				_ = json.NewEncoder(w).Encode(map[string]any{
					"ok": true, "label": "VPS Nha", "enabled": true, "expired": false,
					"daily_limit": 500, "today_used": 12, "rpm_limit": 60, "expires_at": "",
				})
			case "ab_locked":
				_ = json.NewEncoder(w).Encode(map[string]any{
					"ok": true, "label": "Khach A", "enabled": false, "expired": false,
					"daily_limit": 0, "today_used": 0, "rpm_limit": 60,
				})
			case "ab_expired":
				_ = json.NewEncoder(w).Encode(map[string]any{
					"ok": true, "enabled": true, "expired": true, "expires_at": "2025-01-01",
				})
			case "ab_quota":
				_ = json.NewEncoder(w).Encode(map[string]any{
					"ok": true, "enabled": true, "expired": false, "daily_limit": 10, "today_used": 10,
				})
			default:
				w.WriteHeader(http.StatusNotFound)
				_ = json.NewEncoder(w).Encode(map[string]any{
					"ok": false, "error": "API key không tồn tại.",
				})
			}
		default:
			http.NotFound(w, r)
		}
	}))
	defer srv.Close()

	solveURL := srv.URL + "/api/solve-text"

	if res := CheckCaptchaKey(context.Background(), solveURL, ""); !res.Alive || res.Protocol != "health" {
		t.Fatalf("không có key khi server tắt require_key phải sống: %+v", res)
	}
	res := CheckCaptchaKey(context.Background(), solveURL, "ab_live")
	if !res.Alive || res.Status != "alive" || res.Protocol != "key-info" || !strings.Contains(res.Detail, "12/500") {
		t.Fatalf("key sống sai kết quả: %+v", res)
	}
	if res := CheckCaptchaKey(context.Background(), solveURL, "ab_locked"); res.Alive || !strings.Contains(res.Message, "bị khóa") {
		t.Fatalf("key khóa phải báo ngủm: %+v", res)
	}
	if res := CheckCaptchaKey(context.Background(), solveURL, "ab_expired"); res.Alive || !strings.Contains(res.Message, "hết hạn") {
		t.Fatalf("key hết hạn phải báo ngủm: %+v", res)
	}
	if res := CheckCaptchaKey(context.Background(), solveURL, "ab_quota"); res.Alive || !strings.Contains(res.Message, "hết lượt") {
		t.Fatalf("key hết lượt phải báo ngủm: %+v", res)
	}
	if res := CheckCaptchaKey(context.Background(), solveURL, "ab_missing"); res.Alive || res.Status != "dead" {
		t.Fatalf("key không tồn tại phải báo ngủm: %+v", res)
	}
}

func TestCheckCaptchaKeyViaAntiCaptchaAnd2Captcha(t *testing.T) {
	acSrv := httptest.NewServer(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		if r.URL.Path != "/getBalance" {
			http.NotFound(w, r)
			return
		}
		var req struct {
			ClientKey string `json:"clientKey"`
		}
		_ = json.NewDecoder(r.Body).Decode(&req)
		if req.ClientKey == "ac_ok" {
			_ = json.NewEncoder(w).Encode(map[string]any{"errorId": 0, "balance": 12.5})
			return
		}
		_ = json.NewEncoder(w).Encode(map[string]any{"errorId": 1, "errorCode": "ERROR_KEY_DOES_NOT_EXIST"})
	}))
	defer acSrv.Close()

	if res := CheckCaptchaKey(context.Background(), acSrv.URL+"/createTask", "ac_ok"); !res.Alive || res.Protocol != "anticaptcha" {
		t.Fatalf("AntiCaptcha key sống sai: %+v", res)
	}
	if res := CheckCaptchaKey(context.Background(), acSrv.URL+"/createTask", "ac_bad"); res.Alive || res.Protocol != "anticaptcha" {
		t.Fatalf("AntiCaptcha key chết sai: %+v", res)
	}

	twoSrv := httptest.NewServer(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		if r.URL.Path != "/res.php" {
			http.NotFound(w, r)
			return
		}
		if r.URL.Query().Get("key") == "2cap_ok" {
			_ = json.NewEncoder(w).Encode(map[string]any{"status": 1, "request": "99.50"})
			return
		}
		_ = json.NewEncoder(w).Encode(map[string]any{"status": 0, "request": "ERROR_WRONG_USER_KEY"})
	}))
	defer twoSrv.Close()

	if res := CheckCaptchaKey(context.Background(), twoSrv.URL+"/in.php", "2cap_ok"); !res.Alive || res.Protocol != "2captcha" {
		t.Fatalf("2Captcha key sống sai: %+v", res)
	}
	if res := CheckCaptchaKey(context.Background(), twoSrv.URL+"/in.php", "2cap_bad"); res.Alive || res.Protocol != "2captcha" {
		t.Fatalf("2Captcha key chết sai: %+v", res)
	}
}

func TestCheckCaptchaKeyViaAuthProbe(t *testing.T) {
	srv := httptest.NewServer(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		if r.URL.Path != "/custom-solve" {
			http.NotFound(w, r)
			return
		}
		key := r.Header.Get("X-API-Key")
		switch key {
		case "good_key":
			w.WriteHeader(http.StatusBadRequest)
			_, _ = w.Write([]byte(`{"error":"Thiếu ảnh captcha"}`))
		case "bad_403":
			w.WriteHeader(http.StatusForbidden)
			_, _ = w.Write([]byte(`{"error":"Invalid API key"}`))
		default:
			w.WriteHeader(http.StatusOK)
			_, _ = w.Write([]byte("false|Sai key"))
		}
	}))
	defer srv.Close()

	endpoint := srv.URL + "/custom-solve"
	if res := CheckCaptchaKey(context.Background(), endpoint, "good_key"); !res.Alive || res.Protocol != "probe" {
		t.Fatalf("Auth probe key sống sai: %+v", res)
	}
	if res := CheckCaptchaKey(context.Background(), endpoint, "bad_403"); res.Alive || res.Status != "dead" {
		t.Fatalf("Auth probe 403 phải ngủm: %+v", res)
	}
	if res := CheckCaptchaKey(context.Background(), endpoint, "bad_text"); res.Alive || res.Status != "dead" {
		t.Fatalf("Auth probe false|Sai key phải ngủm: %+v", res)
	}
}
