// GameUtil — MOD X - H TEAM (ModX_Game).
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using UnityEngine;


public class mSystem
{
// Fields
public static bool isTest; // 0x0
public static string strAdmob; // 0x4
public static string publicID; // 0x8
public static string android_pack; // 0xC
public static int clientType = 4; // 0x10
public static sbyte LANGUAGE; // 0x14
public static sbyte curINAPP; // 0x15
public static sbyte maxINAPP = 5; // 0x16

// Methods

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public static void platformStubA() { }
public static void gcc() { }
public static void createAdmob() { }

// RVA: 0x20CA40 Offset: 0x20B640 VA: 0x1020CA40
public static string getTimeCountDown(long a, int b, bool c, bool d) {
    long total = (a + (long)b * 1000 - TimeUtils.GetCurrentTimeMillis()) / 1000;
    if (total < 1) {
        return string.Empty;
    }
    if (c) {
        return total.ToString() + string.Empty;
    }
    long days = 0;
    long hours = 0;
    long minutes = total / 60;
    long seconds = total;
    if (total >= 86400) {
        days = total / 86400;
        hours = (total - days * 86400) / 3600;
    }
    else if (total >= 3600) {
        hours = total / 3600;
        minutes = (total - hours * 3600) / 60;
    }
    else if (total >= 60) {
        minutes = total / 60;
        seconds = total - minutes * 60;
    }
    if (d) {
        if (days > 0) {
            return days.ToString() + "d";
        }
        if (hours > 0) {
            return hours.ToString() + "h";
        }
        if (minutes > 0) {
            return minutes.ToString() + "m";
        }
        if (seconds > 0) {
            return seconds.ToString() + "s";
        }
    }
    if (days > 0) {
        if (days >= 10) {
            if (hours < 1) {
                return days.ToString() + "d";
            }
            if (hours < 10) {
                return days.ToString() + "d0" + hours.ToString() + "h";
            }
            return days.ToString() + "d" + hours.ToString() + "h";
        }
        else {
            if (hours < 1) {
                return days.ToString() + "d";
            }
            if (hours < 10) {
                return days.ToString() + "d0" + hours.ToString() + "h";
            }
            return days.ToString() + "d" + hours.ToString() + "h";
        }
    }
    if (hours > 0) {
        if (hours >= 10) {
            if (minutes < 1) {
                return hours.ToString() + "h";
            }
            if (minutes < 10) {
                return hours.ToString() + "h0" + minutes.ToString() + "m";
            }
            return hours.ToString() + "h" + minutes.ToString() + "m";
        }
        else {
            if (minutes < 1) {
                return hours.ToString() + "h";
            }
            if (minutes < 10) {
                return hours.ToString() + "h0" + minutes.ToString() + "m";
            }
            return hours.ToString() + "h" + minutes.ToString() + "m";
        }
    }
    if (minutes > 0) {
        if (minutes >= 10) {
            if (seconds < 10) {
                return minutes.ToString() + "m0" + seconds.ToString() + string.Empty;
            }
            return minutes.ToString() + "m" + seconds.ToString() + string.Empty;
        }
        else {
            if (seconds < 10) {
                return minutes.ToString() + "m0" + seconds.ToString() + string.Empty;
            }
            return minutes.ToString() + "m" + seconds.ToString() + string.Empty;
        }
    }
    if (seconds < 10) {
        return "0" + seconds.ToString() + string.Empty;
    }
    return seconds.ToString() + string.Empty;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public static void platformStubB() { }

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public static void platformStubC() { }

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public static void platformStubD() { }

// RVA: 0x20D170 Offset: 0x20BD70 VA: 0x1020D170
public static string numberTostring(long a) {
    string s = a.ToString() + string.Empty;
    bool neg = false;
    try {
        string suffix = string.Empty;
        int qLen = 0;
        if (a < 0) {
            neg = true;
            a = -a;
            s = a.ToString() + string.Empty;
        }
        if (a >= 1000000000) {
            suffix = " Tỉ";
            a /= 1000000000;
            string q = a.ToString() + string.Empty;
            qLen = q.Length;
        }
        else if (a >= 1000000) {
            suffix = " Tr";
            a /= 1000000;
            string q = a.ToString() + string.Empty;
            qLen = q.Length;
        }
        else if (a >= 1000) {
            suffix = " K";
            a /= 1000;
            string q = a.ToString() + string.Empty;
            qLen = q.Length;
        }
        else {
            if (neg) {
                return "-" + s;
            }
            return s;
        }
        int frac = int.Parse(s.Substring(qLen, 2));
        if (frac == 0) {
            s = string.Concat(s.Substring(0, qLen), suffix);
        }
        else if (frac % 10 == 0) {
            s = string.Concat(s.Substring(0, qLen), ",", s.Substring(qLen, 1), suffix);
        }
        else {
            s = string.Concat(s.Substring(0, qLen), ",", s.Substring(qLen, 2), suffix);
        }
    } catch (Exception) { }
    if (neg) {
        return "-" + s;
    }
    return s;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public static void platformStubE() { }

// RVA: 0x20D730 Offset: 0x20C330 VA: 0x1020D730
public static void paintBigNumbers(mGraphics a) {
    if (GameScr.intArray_ibs == null) return;
    for (int i = 0; i < 5; i++) {
        if (GameScr.intArray_ibs[i] != -1) {
            if (GameCanvas.isPaint(GameScr.intArray_ibn[i], GameScr.intArray_ibo[i])) {
                int t = GameScr.intArray_ibt[i];
                if (t == mFont.RED) {
                    mFont.bigNumber_red.drawString(a, GameScr.stringArray_ibm[i], GameScr.intArray_ibn[i], GameScr.intArray_ibo[i], mFont.CENTER);
                }
                else if (t == mFont.YELLOW) {
                    mFont.bigNumber_yellow.drawString(a, GameScr.stringArray_ibm[i], GameScr.intArray_ibn[i], GameScr.intArray_ibo[i], mFont.CENTER);
                }
                else if (t == mFont.GREEN) {
                    mFont.bigNumber_green.drawString(a, GameScr.stringArray_ibm[i], GameScr.intArray_ibn[i], GameScr.intArray_ibo[i], mFont.CENTER);
                }
                else if (t == mFont.ORANGE) {
                    mFont.bigNumber_orange.drawString(a, GameScr.stringArray_ibm[i], GameScr.intArray_ibn[i], GameScr.intArray_ibo[i], mFont.CENTER);
                }
                else if (t == mFont.FATAL) {
                    mFont.bigNumber_yellow.DrawStyledText(a, GameScr.stringArray_ibm[i], GameScr.intArray_ibn[i], GameScr.intArray_ibo[i], mFont.CENTER, mFont.bigNumber_black);
                }
                else if (t == mFont.FATAL_ME) {
                    mFont.bigNumber_green.DrawStyledText(a, GameScr.stringArray_ibm[i], GameScr.intArray_ibn[i], GameScr.intArray_ibo[i], mFont.CENTER, mFont.bigNumber_black);
                }
                else if (t == mFont.MISS) {
                    mFont.bigNumber_While.DrawStyledText(a, GameScr.stringArray_ibm[i], GameScr.intArray_ibn[i], GameScr.intArray_ibo[i], mFont.CENTER, mFont.tahoma_7_grey);
                }
                else if (t == mFont.ADDMONEY) {
                    mFont.bigNumber_yellow.DrawStyledText(a, GameScr.stringArray_ibm[i], GameScr.intArray_ibn[i], GameScr.intArray_ibo[i], mFont.CENTER, mFont.bigNumber_black);
                }
                else if (t == mFont.MISS_ME) {
                    mFont.bigNumber_While.DrawStyledText(a, GameScr.stringArray_ibm[i], GameScr.intArray_ibn[i], GameScr.intArray_ibo[i], mFont.CENTER, mFont.bigNumber_black);
                }
                else if (t == mFont.HP) {
                    mFont.bigNumber_red.DrawStyledText(a, GameScr.stringArray_ibm[i], GameScr.intArray_ibn[i], GameScr.intArray_ibo[i], mFont.CENTER, mFont.bigNumber_black);
                }
                else if (t == mFont.MP) {
                    mFont.bigNumber_blue.DrawStyledText(a, GameScr.stringArray_ibm[i], GameScr.intArray_ibn[i], GameScr.intArray_ibo[i], mFont.CENTER, mFont.bigNumber_black);
                }
            }
        }
    }
    return;
}

// RVA: 0x20D550 Offset: 0x20C150 VA: 0x1020D550
public static void callHotlinePC() {
    Application.OpenURL(AutoController.websiteUrl);
    return;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public static void println(object a) { }

// RVA: 0x20E0C0 Offset: 0x20CCC0 VA: 0x1020E0C0
public static void paintBigNumbersAlt(mGraphics a) {
    if (Main.isResBase) {
        paintBigNumbers(a);
        return;
    }
    if (GameScr.intArray_ibs == null) return;
    for (int i = 0; i < 5; i++) {
        if (GameScr.intArray_ibs[i] != -1) {
            if (GameCanvas.isPaint(GameScr.intArray_ibn[i], GameScr.intArray_ibo[i])) {
                int t = GameScr.intArray_ibt[i];
                string s = GameScr.stringArray_ibm[i];
                int x = GameScr.intArray_ibn[i];
                int y = GameScr.intArray_ibo[i];
                BitmapFont font = null;
                mFont mf = null;
                string txt = s;
                if (t == mFont.RED) mf = mFont.bigNumber_red;
                else if (t == mFont.YELLOW) font = BitmapFont.defaultFont;
                else if (t == mFont.GREEN) font = BitmapFont.manaFont;
                else if (t == mFont.FATAL) { mFont.bigNumber_yellow.DrawStyledText(a, s, x, y, mFont.CENTER, mFont.bigNumber_black); continue; }
                else if (t == mFont.FATAL_ME) font = BitmapFont.manaFont;
                else if (t == mFont.MISS) font = BitmapFont.strokeFont;
                else if (t == mFont.ORANGE) mf = mFont.bigNumber_orange;
                else if (t == mFont.ADDMONEY) font = BitmapFont.defaultFont;
                else if (t == mFont.MISS_ME) font = BitmapFont.strokeFont;
                else if (t == mFont.HP) font = BitmapFont.damageFont;
                else if (t == mFont.MP) font = BitmapFont.hpFont;
                else if (t == 0x66) font = BitmapFont.damageFont;
                else if (t == 0x67) font = BitmapFont.hpFont;
                else if (t == 0x6b) font = BitmapFont.strokeFont;
                else if (t == 100) font = BitmapFont.goldFont;
                else if (t == 0x65) { font = BitmapFont.expFont; txt = string.Concat("`", s); }
                else if (t == 0x68) font = BitmapFont.defaultFont;
                else if (t == 0x69) font = BitmapFont.jp_jzw;
                else if (t == 0x6a) font = BitmapFont.manaFont;
                if (font != null) font.DrawText(a, txt, x, y, mFont.CENTER);
                else if (mf != null) mf.drawString(a, txt, x, y, mFont.CENTER);
            }
        }
    }
    return;
}


// RVA: 0x20D5C0 Offset: 0x20C1C0 VA: 0x1020D5C0
public static void paintPopUp2(mGraphics a, int b, int c, int d, int e) {
  // IL2CPP (VA 0x1020D5C0): a==null -> THROW NRE (test ecx,ecx; jz 0x1020d5eb; jmp 0x100bdbd0);
  // src's `if (a != null)` guard was invented.
  a.FillRectBordered(b, c, d + 10, e, 0, 0x5a);
  return;
}

// RVA: 0x20D640 Offset: 0x20C240 VA: 0x1020D640
public static void onConnectionFail() {
    Controller.isConnectionFail = true;
    UnityEngine.Debug.LogError(">>>>>>>> Controller.isConnectionFail = true;");
    return;
}

// RVA: 0x20C9C0 Offset: 0x20B5C0 VA: 0x1020C9C0
static mSystem() { }

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public static void platformStubF() { }

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public static void platformStubG() { }

// RVA: 0x20D600 Offset: 0x20C200 VA: 0x1020D600
public static void onDisconnected() {
  Controller.isConnectOK = 1 != 0;
  return;
}

// RVA: 0x20D5F0 Offset: 0x20C1F0 VA: 0x1020D5F0
public static long CurrentTimeMillis() {
  return TimeUtils.GetCurrentTimeMillis();
}

// RVA: 0x20CA00 Offset: 0x20B600 VA: 0x1020CA00
public static void exitWP() {
  mSystem.curINAPP = 0;
  return;
}

// RVA: 0x20D6E0 Offset: 0x20C2E0 VA: 0x1020D6E0
public static void endKey() {
  Controller.isDisconnected = 1 != 0;
  return;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public static void platformStubH() { }

// RVA: 0x20EC60 Offset: 0x20D860 VA: 0x1020EC60
public static SpritePart getFraImage(string a) {
    ImageCacheEntry rec = ImgByName.getImagePath(a, ImgByName.hashImagePath);
    if (rec == null || rec.image == null) {
        return null;
    }
    int kind = rec.kind > 0 ? rec.kind : 1;
    int h = rec.image.getWidth() / kind;
    if (h < 1) {
        h = 1;
    }
    return new SpritePart(rec.image, rec.image.getHeight(), h);
}

// RVA: 0x20ED30 Offset: 0x20D930 VA: 0x1020ED30
public static Image loadImage(string a) {
    return GameCanvas.LoadImage(a);
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public static void exitGame() {
  return;
}
}







