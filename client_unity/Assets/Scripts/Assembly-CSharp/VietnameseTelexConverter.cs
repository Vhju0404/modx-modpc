// VietnameseTelexConverter — MOD X - H TEAM (ModX_Game).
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


public class VietnameseTelexConverter
{
// Methods

// RVA: 0x1E46B0 Offset: 0x1E32B0 VA: 0x101E46B0
public static string ConvertTelex(string a) {
    if (a.Length < 2)
    {
        return a;
    }
    string suffix = a.Substring(a.Length - 2);
    switch (suffix)
    {
        case "ệj": return string.Concat(a.Substring(0, a.Length - 2), "êj");
        case "ểr": return string.Concat(a.Substring(0, a.Length - 2), "êr");
        case "ổr": return string.Concat(a.Substring(0, a.Length - 2), "ôr");
        case "ạj": return string.Concat(a.Substring(0, a.Length - 2), "aj");
        case "ảr": return string.Concat(a.Substring(0, a.Length - 2), "ar");
        case "ẳr": return string.Concat(a.Substring(0, a.Length - 2), "ăr");
        case "ấs": return string.Concat(a.Substring(0, a.Length - 2), "âs");
        case "ềf": return string.Concat(a.Substring(0, a.Length - 2), "êf");
        case "ờf": return string.Concat(a.Substring(0, a.Length - 2), "ơf");
        case "ừf": return string.Concat(a.Substring(0, a.Length - 2), "ưf");
        case "ễx": return string.Concat(a.Substring(0, a.Length - 2), "êx");
        case "ẽx": return string.Concat(a.Substring(0, a.Length - 2), "ex");
        case "ỉr": return string.Concat(a.Substring(0, a.Length - 2), "ir");
        case "ủr": return string.Concat(a.Substring(0, a.Length - 2), "ur");
        case "ỷr": return string.Concat(a.Substring(0, a.Length - 2), "yr");
        case "ẩr": return string.Concat(a.Substring(0, a.Length - 2), "âr");
        case "ứs": return string.Concat(a.Substring(0, a.Length - 2), "ưs");
        case "ẫx": return string.Concat(a.Substring(0, a.Length - 2), "âx");
        case "ỡx": return string.Concat(a.Substring(0, a.Length - 2), "ơx");
        case "ỹx": return string.Concat(a.Substring(0, a.Length - 2), "yx");
        case "ửr": return string.Concat(a.Substring(0, a.Length - 2), "ưr");
        case "ẻr": return string.Concat(a.Substring(0, a.Length - 2), "er");
        case "ớs": return string.Concat(a.Substring(0, a.Length - 2), "ơs");
        case "ỗx": return string.Concat(a.Substring(0, a.Length - 2), "ôx");
        case "ữx": return string.Concat(a.Substring(0, a.Length - 2), "ưx");
        case "ọj": return string.Concat(a.Substring(0, a.Length - 2), "oj");
        case "ỏr": return string.Concat(a.Substring(0, a.Length - 2), "or");
        case "ởr": return string.Concat(a.Substring(0, a.Length - 2), "ơr");
        case "ợj": return string.Concat(a.Substring(0, a.Length - 2), "ơj");
        case "ỵj": return string.Concat(a.Substring(0, a.Length - 2), "yj");
        case "ậj": return string.Concat(a.Substring(0, a.Length - 2), "âj");
        case "ốs": return string.Concat(a.Substring(0, a.Length - 2), "ôs");
        case "ắs": return string.Concat(a.Substring(0, a.Length - 2), "ăs");
        case "ếs": return string.Concat(a.Substring(0, a.Length - 2), "ês");
        case "ộj": return string.Concat(a.Substring(0, a.Length - 2), "ôj");
        case "ựj": return string.Concat(a.Substring(0, a.Length - 2), "ưj");
        case "ặj": return string.Concat(a.Substring(0, a.Length - 2), "ăj");
        case "ẹj": return string.Concat(a.Substring(0, a.Length - 2), "ej");
        case "ằf": return string.Concat(a.Substring(0, a.Length - 2), "ăf");
        case "ee": return string.Concat(a.Substring(0, a.Length - 2), "ê");
        case "ef": return string.Concat(a.Substring(0, a.Length - 2), "è");
        case "if": return string.Concat(a.Substring(0, a.Length - 2), "ì");
        case "âf": return string.Concat(a.Substring(0, a.Length - 2), "ầ");
        case "ôf": return string.Concat(a.Substring(0, a.Length - 2), "ồ");
        case "âa": return string.Concat(a.Substring(0, a.Length - 2), "aa");
        case "ej": return string.Concat(a.Substring(0, a.Length - 2), "ẹ");
        case "ôj": return string.Concat(a.Substring(0, a.Length - 2), "ộ");
        case "ôo": return string.Concat(a.Substring(0, a.Length - 2), "oo");
        case "ơj": return string.Concat(a.Substring(0, a.Length - 2), "ợ");
        case "ăr": return string.Concat(a.Substring(0, a.Length - 2), "ẳ");
        case "ăs": return string.Concat(a.Substring(0, a.Length - 2), "ắ");
        case "ưj": return string.Concat(a.Substring(0, a.Length - 2), "ự");
        case "ôs": return string.Concat(a.Substring(0, a.Length - 2), "ố");
        case "ós": return string.Concat(a.Substring(0, a.Length - 2), "os");
        case "er": return string.Concat(a.Substring(0, a.Length - 2), "ẻ");
        case "aj": return string.Concat(a.Substring(0, a.Length - 2), "ạ");
        case "ij": return string.Concat(a.Substring(0, a.Length - 2), "ị");
        case "ur": return string.Concat(a.Substring(0, a.Length - 2), "ủ");
        case "âj": return string.Concat(a.Substring(0, a.Length - 2), "ậ");
        case "ôr": return string.Concat(a.Substring(0, a.Length - 2), "ổ");
        case "ơf": return string.Concat(a.Substring(0, a.Length - 2), "ờ");
        case "es": return string.Concat(a.Substring(0, a.Length - 2), "é");
        case "us": return string.Concat(a.Substring(0, a.Length - 2), "ú");
        case "ăw": return string.Concat(a.Substring(0, a.Length - 2), "aw");
        case "ưf": return string.Concat(a.Substring(0, a.Length - 2), "ừ");
        case "af": return string.Concat(a.Substring(0, a.Length - 2), "à");
        case "ìf": return string.Concat(a.Substring(0, a.Length - 2), "if");
        case "õx": return string.Concat(a.Substring(0, a.Length - 2), "ox");
        case "uw": return string.Concat(a.Substring(0, a.Length - 2), "ư");
        case "ex": return string.Concat(a.Substring(0, a.Length - 2), "ẽ");
        case "ux": return string.Concat(a.Substring(0, a.Length - 2), "ũ");
        case "aa": return string.Concat(a.Substring(0, a.Length - 2), "â");
        case "âs": return string.Concat(a.Substring(0, a.Length - 2), "ấ");
        case "és": return string.Concat(a.Substring(0, a.Length - 2), "es");
        case "ăx": return string.Concat(a.Substring(0, a.Length - 2), "ẵ");
        case "ir": return string.Concat(a.Substring(0, a.Length - 2), "ỉ");
        case "yr": return string.Concat(a.Substring(0, a.Length - 2), "ỷ");
        case "ãx": return string.Concat(a.Substring(0, a.Length - 2), "ax");
        case "âr": return string.Concat(a.Substring(0, a.Length - 2), "ẩ");
        case "is": return string.Concat(a.Substring(0, a.Length - 2), "í");
        case "ys": return string.Concat(a.Substring(0, a.Length - 2), "ý");
        case "ôx": return string.Concat(a.Substring(0, a.Length - 2), "ỗ");
        case "ơx": return string.Concat(a.Substring(0, a.Length - 2), "ỡ");
        case "ũx": return string.Concat(a.Substring(0, a.Length - 2), "ux");
        case "ĩx": return string.Concat(a.Substring(0, a.Length - 2), "ix");
        case "ax": return string.Concat(a.Substring(0, a.Length - 2), "ã");
        case "ix": return string.Concat(a.Substring(0, a.Length - 2), "ĩ");
        case "yx": return string.Concat(a.Substring(0, a.Length - 2), "ỹ");
        case "âx": return string.Concat(a.Substring(0, a.Length - 2), "ẫ");
        case "êx": return string.Concat(a.Substring(0, a.Length - 2), "ễ");
        case "ís": return string.Concat(a.Substring(0, a.Length - 2), "is");
        case "ýs": return string.Concat(a.Substring(0, a.Length - 2), "ys");
        case "ưx": return string.Concat(a.Substring(0, a.Length - 2), "ữ");
        case "ăf": return string.Concat(a.Substring(0, a.Length - 2), "ằ");
        case "ơw": return string.Concat(a.Substring(0, a.Length - 2), "ow");
        case "ox": return string.Concat(a.Substring(0, a.Length - 2), "õ");
        case "ưw": return string.Concat(a.Substring(0, a.Length - 2), "uu");
        case "ùf": return string.Concat(a.Substring(0, a.Length - 2), "uf");
        case "uf": return string.Concat(a.Substring(0, a.Length - 2), "ù");
        case "yf": return string.Concat(a.Substring(0, a.Length - 2), "ỳ");
        case "èf": return string.Concat(a.Substring(0, a.Length - 2), "ef");
        case "ơr": return string.Concat(a.Substring(0, a.Length - 2), "ở");
        case "òf": return string.Concat(a.Substring(0, a.Length - 2), "of");
        case "aw": return string.Concat(a.Substring(0, a.Length - 2), "ă");
        case "ow": return string.Concat(a.Substring(0, a.Length - 2), "ơ");
        case "ăj": return string.Concat(a.Substring(0, a.Length - 2), "ặ");
        case "ơs": return string.Concat(a.Substring(0, a.Length - 2), "ớ");
        case "ưs": return string.Concat(a.Substring(0, a.Length - 2), "ứ");
        case "ưr": return string.Concat(a.Substring(0, a.Length - 2), "ử");
        case "ás": return string.Concat(a.Substring(0, a.Length - 2), "as");
        case "ês": return string.Concat(a.Substring(0, a.Length - 2), "ế");
        case "dd": return string.Concat(a.Substring(0, a.Length - 2), "đ");
        case "ar": return string.Concat(a.Substring(0, a.Length - 2), "ả");
        case "ús": return string.Concat(a.Substring(0, a.Length - 2), "us");
        case "or": return string.Concat(a.Substring(0, a.Length - 2), "ỏ");
        case "uj": return string.Concat(a.Substring(0, a.Length - 2), "ụ");
        case "êr": return string.Concat(a.Substring(0, a.Length - 2), "ể");
        case "as": return string.Concat(a.Substring(0, a.Length - 2), "á");
        case "os": return string.Concat(a.Substring(0, a.Length - 2), "ó");
        case "oo": return string.Concat(a.Substring(0, a.Length - 2), "ô");
        case "đd": return string.Concat(a.Substring(0, a.Length - 2), "dd");
        case "oj": return string.Concat(a.Substring(0, a.Length - 2), "ọ");
        case "yj": return string.Concat(a.Substring(0, a.Length - 2), "ỵ");
        case "êj": return string.Concat(a.Substring(0, a.Length - 2), "ệ");
        case "êe": return string.Concat(a.Substring(0, a.Length - 2), "ee");
        case "of": return string.Concat(a.Substring(0, a.Length - 2), "ò");
        case "àf": return string.Concat(a.Substring(0, a.Length - 2), "af");
        case "êf": return string.Concat(a.Substring(0, a.Length - 2), "ề");
        case "ẵ": return string.Concat(a.Substring(0, a.Length - 2), "ăx");
        case "ồf": return string.Concat(a.Substring(0, a.Length - 2), "ôf");
        case "ỳf": return string.Concat(a.Substring(0, a.Length - 2), "yf");
        case "ầf": return string.Concat(a.Substring(0, a.Length - 2), "âf");
        case "ịj": return string.Concat(a.Substring(0, a.Length - 2), "ij");
        case "ụj": return string.Concat(a.Substring(0, a.Length - 2), "uj");
    }
    return a;
}
}


