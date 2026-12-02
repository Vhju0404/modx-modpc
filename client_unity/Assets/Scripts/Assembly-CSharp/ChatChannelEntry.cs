// ChatChannelEntry — MOD X - H TEAM (ModX_Game).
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


public class ChatChannelEntry
{
// Fields
public string name_lwo; // 0x8
public int id_lwp; // 0xC
public bool active_lwq; // 0x10
public List<ChatLine> entries_lwr; // 0x14
}


