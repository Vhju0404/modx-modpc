// File captcha_check.go kiểm tra trạng thái sống/chết của API Key Captcha trực tiếp từ QLTK
// theo 4 tầng không giải ảnh: /api/key-info (server cục bộ/VPS) -> /getBalance -> /res.php -> auth probe.
package launcher

import (
	"bytes"
	"context"
	"encoding/json"
	"fmt"
	"io"
	"net/http"
	"net/url"
	"strconv"
	"strings"
	"time"
)

const (
	captchaCheckTimeout  = 8 * time.Second
	captchaCheckMaxBytes = 64 * 1024
)

// CaptchaCheckResult chứa kết quả kiểm tra API Key & máy chủ Captcha trả về cho giao diện QLTK.
type CaptchaCheckResult struct {
	Alive     bool   `json:"alive"`
	Status    string `json:"status"` // "alive", "dead", "warn", "error"
	Message   string `json:"message"`
	Detail    string `json:"detail"`
	LatencyMs int64  `json:"latencyMs"`
	Protocol  string `json:"protocol"`
}

// CheckCaptchaKey kiểm tra link API và key Captcha có hoạt động hay đã khóa/hết hạn/hết lượt.
func CheckCaptchaKey(ctx context.Context, rawURL, apiKey string) CaptchaCheckResult {
	if ctx == nil {
		ctx = context.Background()
	}
	targetURL := EffectiveCaptchaURL(rawURL)
	key := strings.TrimSpace(apiKey)
	parsed, err := url.Parse(targetURL)
	if err != nil || (parsed.Scheme != "http" && parsed.Scheme != "https") || strings.TrimSpace(parsed.Host) == "" {
		return CaptchaCheckResult{
			Status:  "error",
			Message: "Link API phải bắt đầu bằng http:// hoặc https:// và có địa chỉ máy chủ hợp lệ",
		}
	}

	origin := parsed.Scheme + "://" + parsed.Host
	client := &http.Client{Timeout: captchaCheckTimeout}

	if key == "" {
		return checkServerWithoutKey(ctx, client, origin)
	}

	if res, matched := checkViaKeyInfo(ctx, client, origin, key); matched {
		return res
	}
	if res, matched := checkViaGetBalance(ctx, client, origin, key); matched {
		return res
	}
	if res, matched := checkVia2Captcha(ctx, client, origin, key); matched {
		return res
	}
	return checkViaAuthProbe(ctx, client, targetURL, key)
}

func doBoundedRequest(ctx context.Context, client *http.Client, req *http.Request) (int, []byte, int64, error) {
	req = req.WithContext(ctx)
	req.Header.Set("User-Agent", "ModX-HTeam-QLTK/2.0")
	start := time.Now()
	resp, err := client.Do(req)
	latency := time.Since(start).Milliseconds()
	if err != nil {
		return 0, nil, latency, err
	}
	defer resp.Body.Close()
	body, readErr := io.ReadAll(io.LimitReader(resp.Body, captchaCheckMaxBytes))
	if readErr != nil {
		return resp.StatusCode, nil, latency, readErr
	}
	return resp.StatusCode, body, latency, nil
}

func formatNetErr(err error) string {
	msg := strings.TrimSpace(err.Error())
	lower := strings.ToLower(msg)
	switch {
	case strings.Contains(lower, "timeout") || strings.Contains(lower, "deadline exceeded"):
		return "Quá thời gian kết nối server (timeout — kiểm tra IP/Port/Firewall VPS)"
	case strings.Contains(lower, "refused"):
		return "Server từ chối kết nối (VPS chưa bật server hoặc sai cổng)"
	case strings.Contains(lower, "no such host"):
		return "Không phân giải được tên miền máy chủ"
	default:
		if len(msg) > 120 {
			msg = msg[:120] + "..."
		}
		return "Không kết nối được server: " + msg
	}
}

func checkServerWithoutKey(ctx context.Context, client *http.Client, origin string) CaptchaCheckResult {
	req, err := http.NewRequest(http.MethodGet, origin+"/api/health", nil)
	if err != nil {
		return CaptchaCheckResult{Status: "error", Message: "URL không hợp lệ"}
	}
	code, body, ms, err := doBoundedRequest(ctx, client, req)
	if err != nil {
		return CaptchaCheckResult{Status: "error", Message: formatNetErr(err), LatencyMs: ms, Protocol: "health"}
	}
	var m map[string]any
	if code == http.StatusOK && json.Unmarshal(body, &m) == nil {
		if _, hasReq := m["require_key"]; hasReq {
			reqKey := asBool(m["require_key"]) || asBool(m["api_key_required"])
			ready := asBool(m["ready"])
			if !reqKey {
				if ready {
					return CaptchaCheckResult{
						Alive:     true,
						Status:    "alive",
						Message:   fmt.Sprintf("Server sống · Không yêu cầu Key (%dms)", ms),
						Detail:    "Engine OCR sẵn sàng",
						LatencyMs: ms,
						Protocol:  "health",
					}
				}
				return CaptchaCheckResult{
					Status:    "dead",
					Message:   "Server bật nhưng Engine OCR chưa sẵn sàng",
					Detail:    asString(m["error"]),
					LatencyMs: ms,
					Protocol:  "health",
				}
			}
			return CaptchaCheckResult{
				Status:    "dead",
				Message:   "Chưa nhập API Key (server đang bật chế độ bắt buộc key)",
				LatencyMs: ms,
				Protocol:  "health",
			}
		}
	}
	return CaptchaCheckResult{
		Status:    "error",
		Message:   "Chưa nhập API Key để kiểm tra",
		LatencyMs: ms,
	}
}

func checkViaKeyInfo(ctx context.Context, client *http.Client, origin, key string) (CaptchaCheckResult, bool) {
	endpoint := origin + "/api/key-info?key=" + url.QueryEscape(key)
	req, err := http.NewRequest(http.MethodGet, endpoint, nil)
	if err != nil {
		return CaptchaCheckResult{}, false
	}
	req.Header.Set("X-API-Key", key)

	code, body, ms, err := doBoundedRequest(ctx, client, req)
	if err != nil {
		return CaptchaCheckResult{
			Status:    "error",
			Message:   formatNetErr(err),
			LatencyMs: ms,
			Protocol:  "key-info",
		}, true
	}

	var m map[string]any
	if err := json.Unmarshal(body, &m); err != nil {
		return CaptchaCheckResult{}, false
	}
	okVal, hasOK := m["ok"].(bool)
	if !hasOK {
		return CaptchaCheckResult{}, false
	}

	if !okVal {
		errText := strings.TrimSpace(asString(m["error"]))
		if errText == "" {
			errText = fmt.Sprintf("HTTP %d", code)
		}
		if code >= 500 {
			return CaptchaCheckResult{
				Alive:     false,
				Status:    "error",
				Message:   errText,
				LatencyMs: ms,
				Protocol:  "key-info",
			}, true
		}
		return CaptchaCheckResult{
			Alive:     false,
			Status:    "dead",
			Message:   "Key ngủm: " + errText,
			LatencyMs: ms,
			Protocol:  "key-info",
		}, true
	}

	enabled := true
	if rawEn, ok := m["enabled"]; ok {
		enabled = asBool(rawEn)
	}
	expired := asBool(m["expired"])
	dailyLimit := asInt(m["daily_limit"])
	todayUsed := asInt(m["today_used"])
	rpmLimit := asInt(m["rpm_limit"])
	label := strings.TrimSpace(asString(m["label"]))
	expiresAt := strings.TrimSpace(asString(m["expires_at"]))

	parts := make([]string, 0, 4)
	if label != "" {
		parts = append(parts, label)
	}
	if dailyLimit > 0 {
		parts = append(parts, fmt.Sprintf("Hôm nay %d/%d", todayUsed, dailyLimit))
	} else {
		parts = append(parts, fmt.Sprintf("Hôm nay %d/∞", todayUsed))
	}
	if rpmLimit > 0 {
		parts = append(parts, fmt.Sprintf("%d/phút", rpmLimit))
	}
	if expiresAt != "" {
		parts = append(parts, "HSD "+expiresAt)
	} else {
		parts = append(parts, "HSD Vĩnh viễn")
	}
	detail := strings.Join(parts, " · ")

	if !enabled {
		return CaptchaCheckResult{
			Alive:     false,
			Status:    "dead",
			Message:   "Key ngủm (đang bị khóa)",
			Detail:    detail,
			LatencyMs: ms,
			Protocol:  "key-info",
		}, true
	}
	if expired {
		return CaptchaCheckResult{
			Alive:     false,
			Status:    "dead",
			Message:   "Key ngủm (đã hết hạn)",
			Detail:    detail,
			LatencyMs: ms,
			Protocol:  "key-info",
		}, true
	}
	if dailyLimit > 0 && todayUsed >= dailyLimit {
		return CaptchaCheckResult{
			Alive:     false,
			Status:    "dead",
			Message:   fmt.Sprintf("Key ngủm (hết lượt hôm nay %d/%d)", todayUsed, dailyLimit),
			Detail:    detail,
			LatencyMs: ms,
			Protocol:  "key-info",
		}, true
	}

	return CaptchaCheckResult{
		Alive:     true,
		Status:    "alive",
		Message:   fmt.Sprintf("Key sống (%dms)", ms),
		Detail:    detail,
		LatencyMs: ms,
		Protocol:  "key-info",
	}, true
}

func checkViaGetBalance(ctx context.Context, client *http.Client, origin, key string) (CaptchaCheckResult, bool) {
	payload, _ := json.Marshal(map[string]string{"clientKey": key})
	req, err := http.NewRequest(http.MethodPost, origin+"/getBalance", bytes.NewReader(payload))
	if err != nil {
		return CaptchaCheckResult{}, false
	}
	req.Header.Set("Content-Type", "application/json")

	_, body, ms, err := doBoundedRequest(ctx, client, req)
	if err != nil {
		return CaptchaCheckResult{}, false
	}
	var m map[string]any
	if json.Unmarshal(body, &m) != nil {
		return CaptchaCheckResult{}, false
	}
	rawErrID, hasErrID := m["errorId"]
	if !hasErrID {
		return CaptchaCheckResult{}, false
	}
	errID := asInt(rawErrID)
	if errID != 0 {
		reason := strings.TrimSpace(asString(m["errorDescription"]))
		if reason == "" {
			reason = strings.TrimSpace(asString(m["errorCode"]))
		}
		if reason == "" {
			reason = fmt.Sprintf("errorId=%d", errID)
		}
		return CaptchaCheckResult{
			Alive:     false,
			Status:    "dead",
			Message:   "Key ngủm: " + reason,
			LatencyMs: ms,
			Protocol:  "anticaptcha",
		}, true
	}

	bal := asFloat(m["balance"])
	if bal <= 0 {
		return CaptchaCheckResult{
			Alive:     false,
			Status:    "dead",
			Message:   "Key ngủm (hết số dư: 0)",
			LatencyMs: ms,
			Protocol:  "anticaptcha",
		}, true
	}
	return CaptchaCheckResult{
		Alive:     true,
		Status:    "alive",
		Message:   fmt.Sprintf("Key sống (%dms)", ms),
		Detail:    fmt.Sprintf("Số dư: %.2f", bal),
		LatencyMs: ms,
		Protocol:  "anticaptcha",
	}, true
}

func checkVia2Captcha(ctx context.Context, client *http.Client, origin, key string) (CaptchaCheckResult, bool) {
	endpoint := origin + "/res.php?action=getbalance&json=1&key=" + url.QueryEscape(key)
	req, err := http.NewRequest(http.MethodGet, endpoint, nil)
	if err != nil {
		return CaptchaCheckResult{}, false
	}
	code, body, ms, err := doBoundedRequest(ctx, client, req)
	if err != nil || code == http.StatusNotFound || code == http.StatusMethodNotAllowed {
		return CaptchaCheckResult{}, false
	}

	var m map[string]any
	if json.Unmarshal(body, &m) == nil {
		if _, hasSt := m["status"]; hasSt {
			reqVal := strings.TrimSpace(asString(m["request"]))
			if asInt(m["status"]) == 1 {
				if bal, err := strconv.ParseFloat(reqVal, 64); err == nil {
					if bal <= 0 {
						return CaptchaCheckResult{
							Alive:     false,
							Status:    "dead",
							Message:   "Key ngủm (hết số dư: 0)",
							LatencyMs: ms,
							Protocol:  "2captcha",
						}, true
					}
					return CaptchaCheckResult{
						Alive:     true,
						Status:    "alive",
						Message:   fmt.Sprintf("Key sống (%dms)", ms),
						Detail:    fmt.Sprintf("Số dư: %.2f", bal),
						LatencyMs: ms,
						Protocol:  "2captcha",
					}, true
				}
				return CaptchaCheckResult{
					Alive:     true,
					Status:    "alive",
					Message:   fmt.Sprintf("Key sống (%dms)", ms),
					Detail:    reqVal,
					LatencyMs: ms,
					Protocol:  "2captcha",
				}, true
			}
			if reqVal == "" {
				reqVal = "Không hợp lệ"
			}
			return CaptchaCheckResult{
				Alive:     false,
				Status:    "dead",
				Message:   "Key ngủm: " + reqVal,
				LatencyMs: ms,
				Protocol:  "2captcha",
			}, true
		}
	}

	txt := strings.TrimSpace(string(body))
	if strings.HasPrefix(strings.ToUpper(txt), "ERROR_") {
		return CaptchaCheckResult{
			Alive:     false,
			Status:    "dead",
			Message:   "Key ngủm: " + txt,
			LatencyMs: ms,
			Protocol:  "2captcha",
		}, true
	}
	if bal, err := strconv.ParseFloat(txt, 64); err == nil {
		if bal <= 0 {
			return CaptchaCheckResult{
				Alive:     false,
				Status:    "dead",
				Message:   "Key ngủm (hết số dư: 0)",
				LatencyMs: ms,
				Protocol:  "2captcha",
			}, true
		}
		return CaptchaCheckResult{
			Alive:     true,
			Status:    "alive",
			Message:   fmt.Sprintf("Key sống (%dms)", ms),
			Detail:    fmt.Sprintf("Số dư: %.2f", bal),
			LatencyMs: ms,
			Protocol:  "2captcha",
		}, true
	}
	return CaptchaCheckResult{}, false
}

func checkViaAuthProbe(ctx context.Context, client *http.Client, targetURL, key string) CaptchaCheckResult {
	form := url.Values{}
	form.Set("key", key)
	req, err := http.NewRequest(http.MethodPost, targetURL, strings.NewReader(form.Encode()))
	if err != nil {
		return CaptchaCheckResult{Status: "error", Message: "Không tạo được yêu cầu kiểm tra"}
	}
	req.Header.Set("Content-Type", "application/x-www-form-urlencoded")
	req.Header.Set("X-API-Key", key)

	code, body, ms, err := doBoundedRequest(ctx, client, req)
	if err != nil {
		return CaptchaCheckResult{Status: "error", Message: formatNetErr(err), LatencyMs: ms, Protocol: "probe"}
	}

	snippet := compactSnippet(string(body), 120)
	lower := strings.ToLower(snippet)

	if code == http.StatusUnauthorized || code == http.StatusForbidden {
		return CaptchaCheckResult{
			Alive:     false,
			Status:    "dead",
			Message:   fmt.Sprintf("Key ngủm (HTTP %d)", code),
			Detail:    snippet,
			LatencyMs: ms,
			Protocol:  "probe",
		}
	}
	if code == http.StatusTooManyRequests {
		return CaptchaCheckResult{
			Alive:     false,
			Status:    "dead",
			Message:   "Key hết lượt / quá giới hạn (HTTP 429)",
			Detail:    snippet,
			LatencyMs: ms,
			Protocol:  "probe",
		}
	}
	if hasAuthFailSignal(lower) {
		return CaptchaCheckResult{
			Alive:     false,
			Status:    "dead",
			Message:   "Key ngủm",
			Detail:    snippet,
			LatencyMs: ms,
			Protocol:  "probe",
		}
	}
	if hasMissingImageSignal(lower) || code == http.StatusBadRequest || code == http.StatusUnprocessableEntity {
		return CaptchaCheckResult{
			Alive:     true,
			Status:    "alive",
			Message:   fmt.Sprintf("Key sống · Server nhận xác thực (%dms)", ms),
			Detail:    snippet,
			LatencyMs: ms,
			Protocol:  "probe",
		}
	}
	if code == http.StatusNotFound {
		return CaptchaCheckResult{
			Alive:     false,
			Status:    "error",
			Message:   "Sai đường dẫn API (HTTP 404)",
			LatencyMs: ms,
			Protocol:  "probe",
		}
	}
	if code >= 500 {
		return CaptchaCheckResult{
			Alive:     false,
			Status:    "error",
			Message:   fmt.Sprintf("Server lỗi HTTP %d", code),
			Detail:    snippet,
			LatencyMs: ms,
			Protocol:  "probe",
		}
	}
	return CaptchaCheckResult{
		Alive:     false,
		Status:    "warn",
		Message:   fmt.Sprintf("Server phản hồi HTTP %d (không xác định rõ key)", code),
		Detail:    snippet,
		LatencyMs: ms,
		Protocol:  "probe",
	}
}

func hasAuthFailSignal(lower string) bool {
	needles := []string{
		"sai key", "sai api", "invalid key", "wrong key", "wrong_user_key",
		"key_does_not_exist", "không tồn tại", "khong ton tai", "bị khóa", "bi khoa",
		"hết hạn", "het han", "expired", "disabled", "unauthorized", "forbidden",
		"hết lượt", "het luot", "hết tiền", "het tien", "hết số dư", "zero_balance",
		"thiếu api key", "thieu api key", "missing api key", "invalid token",
	}
	for _, n := range needles {
		if strings.Contains(lower, n) {
			return true
		}
	}
	return false
}

func hasMissingImageSignal(lower string) bool {
	needles := []string{
		"thiếu ảnh", "thieu anh", "missing image", "no image", "empty image",
		"image required", "captcha required", "missing captcha", "file required",
		"zero_captcha_filesize", "ảnh rỗng", "anh rong",
	}
	for _, n := range needles {
		if strings.Contains(lower, n) {
			return true
		}
	}
	return false
}

func compactSnippet(s string, maxLen int) string {
	s = strings.Join(strings.Fields(s), " ")
	runes := []rune(s)
	if len(runes) > maxLen {
		return string(runes[:maxLen]) + "..."
	}
	return s
}

func asString(v any) string {
	if v == nil {
		return ""
	}
	switch t := v.(type) {
	case string:
		return t
	default:
		return fmt.Sprint(t)
	}
}

func asBool(v any) bool {
	switch t := v.(type) {
	case bool:
		return t
	case float64:
		return t != 0
	case string:
		return strings.EqualFold(t, "true") || t == "1"
	default:
		return false
	}
}

func asInt(v any) int {
	switch t := v.(type) {
	case float64:
		return int(t)
	case int:
		return t
	case string:
		n, _ := strconv.Atoi(strings.TrimSpace(t))
		return n
	default:
		return 0
	}
}

func asFloat(v any) float64 {
	switch t := v.(type) {
	case float64:
		return t
	case int:
		return float64(t)
	case string:
		f, _ := strconv.ParseFloat(strings.TrimSpace(t), 64)
		return f
	default:
		return 0
	}
}
