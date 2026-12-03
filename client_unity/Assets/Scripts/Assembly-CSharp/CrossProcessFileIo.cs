// CrossProcessFileIo — MOD X - H TEAM (ModX_Game).
using System;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

public static class CrossProcessFileIo
{
    private static readonly object ProcessLock = new object();
    private static readonly int[] WriteBackoffMs = new int[] { 15, 30, 60, 100, 150 };
    private static readonly int[] ReadBackoffMs = new int[] { 10, 20, 40, 80 };
    private static readonly Mutex SharedMutex = CreateSharedMutex();

    private static string GetMutexScopeRoot()
    {
        try
        {
            if (Main.isPC || string.IsNullOrEmpty(Main.IMEI)
                || string.Equals(Main.IMEI, "Data\\Rms", StringComparison.OrdinalIgnoreCase)
                || string.Equals(Main.IMEI, "Data/Rms", StringComparison.OrdinalIgnoreCase))
            {
                return Path.GetFullPath("Data");
            }
            return Path.GetFullPath(Main.IMEI);
        }
        catch
        {
            return "Data";
        }
    }

    private static Mutex CreateSharedMutex()
    {
        try
        {
            string normalized = GetMutexScopeRoot().TrimEnd('\\', '/').ToLowerInvariant();
            string hex;
            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(normalized));
                StringBuilder sb = new StringBuilder(16);
                for (int i = 0; i < 8 && i < hash.Length; i++)
                {
                    sb.Append(hash[i].ToString("x2"));
                }
                hex = sb.ToString();
            }
            bool createdNew;
            return new Mutex(false, "Local\\ModX_HTeam_IO_" + hex, out createdNew);
        }
        catch
        {
            return null;
        }
    }

    public static void WithFileMutex(Action action, int timeoutMs = 2500)
    {
        if (action == null)
        {
            return;
        }
        lock (ProcessLock)
        {
            bool acquired = false;
            try
            {
                if (SharedMutex != null)
                {
                    try
                    {
                        acquired = SharedMutex.WaitOne(timeoutMs);
                    }
                    catch (AbandonedMutexException)
                    {
                        acquired = true;
                    }
                }
                action();
            }
            finally
            {
                if (acquired && SharedMutex != null)
                {
                    try
                    {
                        SharedMutex.ReleaseMutex();
                    }
                    catch
                    {
                    }
                }
            }
        }
    }

    public static byte[] ReadBytesSafe(string path)
    {
        if (string.IsNullOrEmpty(path))
        {
            return null;
        }
        byte[] result = null;
        WithFileMutex(delegate
        {
            if (!File.Exists(path))
            {
                return;
            }
            for (int attempt = 0; attempt <= ReadBackoffMs.Length; attempt++)
            {
                try
                {
                    using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                    {
                        int total = (int)fs.Length;
                        byte[] buf = new byte[total];
                        int offset = 0;
                        while (offset < total)
                        {
                            int read = fs.Read(buf, offset, total - offset);
                            if (read <= 0)
                            {
                                break;
                            }
                            offset += read;
                        }
                        result = buf;
                        return;
                    }
                }
                catch (IOException)
                {
                    if (attempt >= ReadBackoffMs.Length)
                    {
                        return;
                    }
                    Thread.Sleep(ReadBackoffMs[attempt]);
                }
                catch (UnauthorizedAccessException)
                {
                    if (attempt >= ReadBackoffMs.Length)
                    {
                        return;
                    }
                    Thread.Sleep(ReadBackoffMs[attempt]);
                }
                catch
                {
                    return;
                }
            }
        });
        return result;
    }

    public static string ReadTextSafe(string path)
    {
        byte[] bytes = ReadBytesSafe(path);
        if (bytes == null)
        {
            return null;
        }
        using (MemoryStream ms = new MemoryStream(bytes))
        using (StreamReader sr = new StreamReader(ms, Encoding.UTF8, true))
        {
            return sr.ReadToEnd();
        }
    }

    public static void WriteBytesAtomic(string path, byte[] data)
    {
        if (string.IsNullOrEmpty(path) || data == null)
        {
            return;
        }
        WithFileMutex(delegate
        {
            string fullPath = Path.GetFullPath(path);
            string dir = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
            int pid = 0;
            try
            {
                pid = Process.GetCurrentProcess().Id;
            }
            catch
            {
            }
            string tmpPath = string.Concat(fullPath, ".tmp.", pid.ToString(), ".", Guid.NewGuid().ToString("N"));
            try
            {
                using (FileStream fs = new FileStream(tmpPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    fs.Write(data, 0, data.Length);
                    fs.Flush(true);
                }
                for (int attempt = 0; attempt <= WriteBackoffMs.Length; attempt++)
                {
                    try
                    {
                        if (File.Exists(fullPath))
                        {
                            try
                            {
                                File.Replace(tmpPath, fullPath, null, true);
                            }
                            catch (PlatformNotSupportedException)
                            {
                                File.Copy(tmpPath, fullPath, true);
                                File.Delete(tmpPath);
                            }
                        }
                        else
                        {
                            File.Move(tmpPath, fullPath);
                        }
                        return;
                    }
                    catch (IOException)
                    {
                        if (attempt >= WriteBackoffMs.Length)
                        {
                            try
                            {
                                File.Copy(tmpPath, fullPath, true);
                            }
                            catch
                            {
                            }
                            return;
                        }
                        Thread.Sleep(WriteBackoffMs[attempt]);
                    }
                    catch (UnauthorizedAccessException)
                    {
                        if (attempt >= WriteBackoffMs.Length)
                        {
                            return;
                        }
                        Thread.Sleep(WriteBackoffMs[attempt]);
                    }
                }
            }
            catch
            {
            }
            finally
            {
                try
                {
                    if (File.Exists(tmpPath))
                    {
                        File.Delete(tmpPath);
                    }
                }
                catch
                {
                }
            }
        });
    }

    public static void WriteTextAtomic(string path, string text)
    {
        WriteBytesAtomic(path, Encoding.UTF8.GetBytes(text ?? string.Empty));
    }

    public static void DeleteSafe(string path)
    {
        if (string.IsNullOrEmpty(path))
        {
            return;
        }
        WithFileMutex(delegate
        {
            try
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch
            {
            }
        });
    }
}
