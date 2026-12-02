// GeClosure122 — MOD X - H TEAM (ModX_Game).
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

// NOTE (M8, round-40 pass-2): this class is NOT a top-level type in the IL2CPP
// binary. dump.cs shows it as [CompilerGenerated] private sealed class ge.gb
// nested inside ge (AutoMapEngine), TypeDefIndex 122. Its Invoke calls
// FindPathRoutine DIRECTLY (native cky @ 0x3F67D0 has a direct
// `call 0x103FB940` at 0x103F6953 — no DLR CallSite/Binder machinery), so the
// class now lives as a nested class inside AutoMapEngine.cs in this tree.
