// IEntity — MOD X - H TEAM (ModX_Game).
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


public interface IEntity
{
// Methods

// RVA: -1 Offset: -1 Slot: 0
int getX();

// RVA: -1 Offset: -1 Slot: 1
int GetY();

// RVA: -1 Offset: -1 Slot: 2
int GetH();

// RVA: -1 Offset: -1 Slot: 3
int GetW();

// RVA: -1 Offset: -1 Slot: 4
void Update();

// RVA: -1 Offset: -1 Slot: 5
bool IsAlive();
}


