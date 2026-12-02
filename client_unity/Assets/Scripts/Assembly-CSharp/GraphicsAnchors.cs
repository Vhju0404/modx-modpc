// Class324Constants — MOD X - H TEAM (ModX_Game).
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


public class GraphicsAnchors
{
// Fields
public static int anchorTopCenter; // 0x0
public static int anchorTopLeft; // 0x4
public static int anchorTopRight; // 0x8
public static int anchorBottomCenter; // 0xC
public static int anchorBottomLeft; // 0x10
public static int anchorBottomRight; // 0x14
public static int anchorCenter; // 0x18
public static int anchorBaseline; // 0x1C
public static int[] intArray_nlm; // 0x20

// Methods

// RVA: 0x2A95D0 Offset: 0x2A81D0 VA: 0x102A95D0
static GraphicsAnchors() {
    anchorTopCenter = mGraphics.TOP | mGraphics.HCENTER;
    anchorTopLeft = mGraphics.TOP | mGraphics.LEFT;
    anchorTopRight = mGraphics.TOP | mGraphics.RIGHT;
    anchorBottomCenter = mGraphics.BOTTOM | mGraphics.HCENTER;
    anchorBottomLeft = mGraphics.BOTTOM | mGraphics.LEFT;
    anchorBottomRight = mGraphics.BOTTOM | mGraphics.RIGHT;
    anchorCenter = mGraphics.VCENTER | mGraphics.HCENTER;
    anchorBaseline = mGraphics.LEFT | mGraphics.VCENTER;
    intArray_nlm = new int[] { 1618168, 1938102, 43488, 16316528, 1628316, 3270903, 3576979, 6999725, 14594155, 8562616, 16026508, 1052688, 13952747, 15268088, 1628316, 2631752, 4079166 };
}
}


