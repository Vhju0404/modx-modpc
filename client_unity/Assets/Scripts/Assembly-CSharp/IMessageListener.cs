// IMessageListener — MOD X - H TEAM (ModX_Game).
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


public interface IMessageListener
{
// Methods

// RVA: -1 Offset: -1 Slot: 0
void createMap(Message a);

// RVA: -1 Offset: -1 Slot: 1
void SetOnline(bool a);

// RVA: -1 Offset: -1 Slot: 2
void SetLoggedIn(bool a);

// RVA: -1 Offset: -1 Slot: 3
void SetActive(bool a);
}


