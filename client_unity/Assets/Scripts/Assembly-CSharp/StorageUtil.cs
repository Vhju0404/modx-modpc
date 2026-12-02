// StorageUtil — MOD X - H TEAM (ModX_Game).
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


public class StorageUtil
{
private static readonly object ioLock = new object();

// Methods

// RVA: 0x25DA30 Offset: 0x25C630 VA: 0x1025DA30
public static void InitStorage() {
    try
    {
        lock (ioLock)
        {
            DirectoryInfo directoryInfo = new DirectoryInfo(Main.IMEI + "/");
            FileInfo[] files = directoryInfo.GetFiles();
            for (int i = 0; i < files.Length; i++)
            {
                files[i].Delete();
            }
        }
    }
    catch
    {
    }
}

// RVA: 0x25DE60 Offset: 0x25CA60 VA: 0x1025DE60
private static byte[] ReadBytes(string a) {
    if (string.IsNullOrEmpty(a))
    {
        return null;
    }
    try
    {
        lock (ioLock)
        {
            using (FileStream fileStream = new FileStream(Main.IMEI + "/" + a, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                int total = (int)fileStream.Length;
                byte[] array = new byte[total];
                int offset = 0;
                while (offset < total)
                {
                    int read = fileStream.Read(array, offset, total - offset);
                    if (read <= 0)
                    {
                        break;
                    }
                    offset += read;
                }
                return array;
            }
        }
    }
    catch (Exception)
    {
        return null;
    }
}

// RVA: 0x25DCC0 Offset: 0x25C8C0 VA: 0x1025DCC0
private static void WriteBytes(string a, byte[] b) {
    if (string.IsNullOrEmpty(a) || b == null)
    {
        return;
    }
    try
    {
        lock (ioLock)
        {
            if (!string.IsNullOrEmpty(Main.IMEI))
            {
                Directory.CreateDirectory(Main.IMEI);
            }
            using (FileStream fileStream = new FileStream(Main.IMEI + "/" + a, FileMode.Create, FileAccess.Write, FileShare.Read))
            {
                fileStream.Write(b, 0, b.Length);
                fileStream.Flush();
            }
        }
    }
    catch
    {
    }
}

// RVA: 0x25D9F0 Offset: 0x25C5F0 VA: 0x1025D9F0
public static string GetRootPath() {
  return Main.IMEI;
}

// RVA: 0x25D9D0 Offset: 0x25C5D0 VA: 0x1025D9D0
public static void SaveValue(string a, int b) {
    WriteBytes(a, BitConverter.GetBytes(b));
}

// RVA: 0x25DBA0 Offset: 0x25C7A0 VA: 0x1025DBA0
public static void SaveText(string a) {
    if (string.IsNullOrEmpty(a))
    {
        return;
    }
    // IL2CPP (VA 0x1025DBA0): filter pushes 0x10ac10e0, empty catch (swallow)
    try
    {
        lock (ioLock)
        {
            File.Delete(Main.IMEI + "/" + a);
        }
    }
    catch
    {
    }
}

// RVA: 0x25E060 Offset: 0x25CC60 VA: 0x1025E060
public static void WriteText(string a, string b) {
    WriteBytes(a, Encoding.UTF8.GetBytes(b ?? string.Empty));
}

// RVA: 0x25D920 Offset: 0x25C520 VA: 0x1025D920
public static int ReadInt(string a) {
    try
    {
        byte[] array = ReadBytes(a);
        if (array != null && array.Length >= 4)
        {
            return BitConverter.ToInt32(array, 0);
        }
    }
    catch (Exception)
    {
        // IL2CPP (VA 0x1025D920): whole-body SEH, catch (Exception) -> -1
        // (handler 0x1025d977, continuation 0x1025d99c `or eax, -1`).
        // A short/corrupt file (< 4 bytes) returns -1 instead of throwing.
    }
    return -1;
}

// RVA: 0x25E040 Offset: 0x25CC40 VA: 0x1025E040
public static void WriteSBytes(string a, sbyte[] b) {
    if (b == null)
    {
        return;
    }
    WriteBytes(a, ByteConverter.ToBytes(b));
}

// RVA: 0x25E0A0 Offset: 0x25CCA0 VA: 0x1025E0A0
public static sbyte[] ReadSBytes(string a) {
    byte[] array = ReadBytes(a);
    if (array == null)
    {
        return null;
    }
    return ByteConverter.ToSBytes(array);
}

// RVA: 0x25E0D0 Offset: 0x25CCD0 VA: 0x1025E0D0
public static string ReadText(string a) {
    byte[] array = ReadBytes(a);
    if (array == null)
    {
        return null;
    }
    return Encoding.UTF8.GetString(array);
}
}


