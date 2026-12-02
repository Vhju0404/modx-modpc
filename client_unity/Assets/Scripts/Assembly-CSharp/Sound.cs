// Sound — MOD X - H TEAM (ModX_Game).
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


public class Sound
{
// Fields
public static int postem; // 0x0
public static int timestart; // 0x4
private static string filenametemp; // 0x8
private static float volumetem; // 0xC
public static bool isSound = true; // 0x10
public static bool isNotPlay; // 0x11
public static bool stopAll; // 0x12
public static AudioSource SoundBGLoop; // 0x14
public static AudioClip[] music; // 0x18
public static GameObject[] player; // 0x1C
public static sbyte MLogin = 1; // 0x20
public static sbyte MBClick = 2; // 0x21
public static sbyte MTone = 3; // 0x22
public static sbyte MSanzu = 4; // 0x23
public static sbyte MChakumi = 5; // 0x24
public static sbyte MChai = 6; // 0x25
public static sbyte MOshin = 7; // 0x26
public static sbyte MEchigo = 8; // 0x27
public static sbyte MKojin = 9; // 0x28
public static sbyte MHaruna = 10; // 0x29
public static sbyte MHirosaki = 11; // 0x2A
public static sbyte MOokaza = 12; // 0x2B
public static sbyte MGiotuyet = 13; // 0x2C
public static sbyte MHangdong = 14; // 0x2D
public static sbyte MDeKeu = 15; // 0x2E
public static sbyte MChimKeu = 16; // 0x2F
public static sbyte MBuocChan = 17; // 0x30
public static sbyte MNuocChay = 18; // 0x31
public static sbyte MBomMau = 19; // 0x32
public static sbyte MKiemGo = 20; // 0x33
public static sbyte MKiem = 21; // 0x34
public static sbyte MTieu = 22; // 0x35
public static sbyte MKunai = 23; // 0x36
public static sbyte MCung = 24; // 0x37
public static sbyte MDao = 25; // 0x38
public static sbyte MQuat = 26; // 0x39
public static sbyte MCung2 = 27; // 0x3A
public static sbyte MTieu2 = 28; // 0x3B
public static sbyte MTieu3 = 29; // 0x3C
public static sbyte MKiem2 = 30; // 0x3D
public static sbyte MKiem3 = 31; // 0x3E
public static sbyte MDao2 = 32; // 0x3F
public static sbyte MDao3 = 33; // 0x40
public static int l1; // 0x44

// Methods

// RVA: 0x29CFB0 Offset: 0x29BBB0 VA: 0x1029CFB0
public static void init() {
    GameObject gameObject = new GameObject();
    gameObject.name = "Audio Player";
    gameObject.transform.position = Vector3.zero;
    gameObject.AddComponent<AudioListener>();
    Sound.SoundBGLoop = gameObject.AddComponent<AudioSource>();
}

// RVA: 0x29D0F0 Offset: 0x29BCF0 VA: 0x1029D0F0
public static void LoadSounds(int[] a, int[] b) {
    if (Sound.player == null)
    {
        if (Sound.music == null)
        {
            Sound.init();
            Sound.l1 = a.Length;
            Sound.player = new GameObject[a.Length + b.Length];
            Sound.music = new AudioClip[a.Length + b.Length];
            int i = 0;
            while (i < Sound.player.Length)
            {
                string prefix;
                int num;
                if (i >= Sound.l1)
                {
                    prefix = "/sound/";
                    num = i - Sound.l1;
                }
                else
                {
                    prefix = "/music/";
                    num = i;
                }
                string text = string.Concat(prefix, num.ToString());
                Sound.getAssetSoundFile(text, i);
                i++;
            }
        }
    }
}

// RVA: 0x29D470 Offset: 0x29C070 VA: 0x1029D470
public static void playSound(int a, float b) {
  Sound.play(Sound.l1 + a, b);
  return;
}

// RVA: 0x29D4D0 Offset: 0x29C0D0 VA: 0x1029D4D0
public static void playSound1(int a, float b) {
  Sound.play(a, b);
  return;
}

// RVA: 0x29D520 Offset: 0x29C120 VA: 0x1029D520
public static void getAssetSoundFile(string a, int b) {
    Sound.stop(b);
    string text = string.Concat("res", a);
    // IL2CPP: op_Equality + brtrue to trailing __load (native 0x1029D520 calls
    // String::op_Equality 0x105DD090, test al,al; jne __load-block). The empty
    // then-branch is load-bearing: it forces csc to emit op_Equality + brtrue
    // with the postem block first and __load last (F3 form, verified vs csc).
    if (Thread.CurrentThread.Name == Main.mainThreadName)
    {
    }
    else
    {
        if (Sound.postem == 0)
        {
            Sound.filenametemp = text;
            Sound.timestart = b;
            Sound.postem = 2;
            int i = 0;
            do
            {
                Thread.Sleep(5);
            } while (Sound.postem != 0 && ++i < 100);
        }
        return;
    }
    Sound.__load(text, b);
}

// RVA: 0x29D730 Offset: 0x29C330 VA: 0x1029D730
public static void stopAllz() {
    if (Sound.music != null)
    {
        for (int i = 0; i < Sound.music.Length; i++)
        {
            Sound.stop(i);
        }
    }
    if (Sound.SoundBGLoop != null)
    {
        AudioSource bgSrc = Sound.SoundBGLoop.GetComponent<AudioSource>();
        if (bgSrc != null)
        {
            bgSrc.Stop();
        }
    }
}

// RVA: 0x29D850 Offset: 0x29C450 VA: 0x1029D850
public static void play(int a, float b) {
  if (Sound.isNotPlay == false) {
    if (GameCanvas.isPlaySound != false) {
      Sound.start(b, a);
    }
  }
  return;
}

// RVA: 0x29D900 Offset: 0x29C500 VA: 0x1029D900
public static void playSoundNatural(int a, float b, bool c) {
    if (Sound.isNotPlay == false)
    {
        b = b - 0.3f;
        if (b <= 0f)
        {
            b = 0.01f;
        }
        Sound.playSoundBGLoop(a, b);
    }
}

// RVA: 0x29D9A0 Offset: 0x29C5A0 VA: 0x1029D9A0
public static void playSoundBGLoop(int a, float b) {
    if (GameCanvas.isPlaySound)
    {
        if (a != SoundMn.AIR_SHIP)
        {
            if (Sound.SoundBGLoop == null)
            {
            }
            else
            {
                if (Sound.SoundBGLoop == null || !Sound.SoundBGLoop.GetComponent<AudioSource>().isPlaying)
                {
                    if (Sound.music == null || a < 0 || a >= Sound.music.Length || Sound.music[a] == null)
                    {
                        return;
                    }
                    AudioSource audioSource = Sound.SoundBGLoop.GetComponent<AudioSource>();
                    if (audioSource == null)
                    {
                        return;
                    }
                    audioSource.loop = true;
                    audioSource.clip = Sound.music[a];
                    audioSource.volume = b;
                    audioSource.Play();
                }
            }
            return;
        }
        b = b + 0.2f;
        Sound.play(a, b);
    }
}

// RVA: 0x29DD00 Offset: 0x29C900 VA: 0x1029DD00
public static void sTopSoundBG(int a) {
    if (Sound.SoundBGLoop != null)
    {
        AudioSource src = Sound.SoundBGLoop.GetComponent<AudioSource>();
        if (src != null)
        {
            src.Stop();
        }
    }
}

// RVA: 0x29DD70 Offset: 0x29C970 VA: 0x1029DD70
public static bool isPlayingSoundBG(int a) {
    if (Sound.SoundBGLoop == null) return false;
    AudioSource src = Sound.SoundBGLoop.GetComponent<AudioSource>();
    return src != null && src.isPlaying;
}

// RVA: 0x29DE40 Offset: 0x29CA40 VA: 0x1029DE40
public static void load(string a, int b) {
    if (Thread.CurrentThread.Name == Main.mainThreadName)
    {
    }
    else
    {
        if (Sound.postem == 0)
        {
            Sound.filenametemp = a;
            Sound.timestart = b;
            Sound.postem = 2;
            int i = 0;
            do
            {
                Thread.Sleep(5);
            } while (Sound.postem != 0 && ++i < 100);
        }
        return;
    }
    Sound.__load(a, b);
}

// RVA: 0x29DFD0 Offset: 0x29CBD0 VA: 0x1029DFD0
private static void _load(string a, int b) {
    if (Sound.postem == 0)
    {
        Sound.filenametemp = a;
        Sound.timestart = b;
        Sound.postem = 2;
            int i = 0;
            do
            {
                Thread.Sleep(5);
            } while (Sound.postem != 0 && ++i < 100);
    }
}

// RVA: 0x29E0B0 Offset: 0x29CCB0 VA: 0x1029E0B0
private static void __load(string a, int b) {
    if (Sound.music == null || Sound.player == null || b < 0 || b >= Sound.music.Length || b >= Sound.player.Length)
    {
        return;
    }
    Sound.music[b] = (AudioClip)Resources.Load(a, typeof(AudioClip));
    GameObject gameObject = GameObject.Find("Main Camera");
    if (gameObject != null)
    {
        if (gameObject.GetComponent<AudioSource>() == null)
        {
            gameObject.AddComponent<AudioSource>();
        }
        Sound.player[b] = gameObject;
    }
}

// RVA: 0x29E220 Offset: 0x29CE20 VA: 0x1029E220
public static void start(float a, int b) {
    // IL2CPP: op_Equality + brtrue to trailing direct block (native 0x1029E220
    // calls String::op_Equality 0x105DD090). Empty then-branch is load-bearing
    // (F3 form, verified vs csc): postem block first, direct block last.
    if (Thread.CurrentThread.Name == Main.mainThreadName)
    {
    }
    else
    {
        if (Sound.postem == 0)
        {
            Sound.volumetem = a;
            Sound.timestart = b;
            Sound.postem = 3;
            int i = 0;
            do
            {
                Thread.Sleep(5);
            } while (Sound.postem != 0 && ++i < 100);
        }
        return;
    }
    if (Sound.player == null || Sound.music == null || b < 0 || b >= Sound.player.Length || b >= Sound.music.Length || Sound.player[b] == null || Sound.music[b] == null)
    {
    }
    else
    {
        AudioSource src = Sound.player[b].GetComponent<AudioSource>();
        if (src != null)
        {
            src.PlayOneShot(Sound.music[b], a);
        }
    }
}

// RVA: 0x29E4A0 Offset: 0x29D0A0 VA: 0x1029E4A0
public static void _start(float a, int b) {
    if (Sound.postem == 0)
    {
        Sound.volumetem = a;
        Sound.timestart = b;
        Sound.postem = 3;
            int i = 0;
            do
            {
                Thread.Sleep(5);
            } while (Sound.postem != 0 && ++i < 100);
    }
}

// RVA: 0x29E560 Offset: 0x29D160 VA: 0x1029E560
public static void __start(float a, int b) {
    if (Sound.player == null || Sound.music == null || b < 0 || b >= Sound.player.Length || b >= Sound.music.Length || Sound.player[b] == null || Sound.music[b] == null)
    {
    }
    else
    {
        AudioSource src = Sound.player[b].GetComponent<AudioSource>();
        if (src != null)
        {
            src.PlayOneShot(Sound.music[b], a);
        }
    }
}

// RVA: 0x29E680 Offset: 0x29D280 VA: 0x1029E680
public static void stop(int a) {
    // IL2CPP: op_Equality + brtrue to trailing direct block (native 0x1029E680
    // calls String::op_Equality 0x105DD090). Empty then-branch is load-bearing
    // (F3 form, verified vs csc): postem block first, direct block last.
    if (Thread.CurrentThread.Name == Main.mainThreadName)
    {
    }
    else
    {
        if (Sound.postem == 0)
        {
            Sound.timestart = a;
            Sound.postem = 4;
            int i = 0;
            do
            {
                Thread.Sleep(5);
            } while (Sound.postem != 0 && ++i < 100);
        }
        return;
    }
    if (Sound.player != null && a >= 0 && a < Sound.player.Length && Sound.player[a] != null)
    {
        AudioSource src = Sound.player[a].GetComponent<AudioSource>();
        if (src != null)
        {
            src.Stop();
        }
    }
}

// RVA: 0x29E8D0 Offset: 0x29D4D0 VA: 0x1029E8D0
public static void _stop(int a) {
    if (Sound.postem == 0)
    {
        Sound.timestart = a;
        Sound.postem = 4;
            int i = 0;
            do
            {
                Thread.Sleep(5);
            } while (Sound.postem != 0 && ++i < 100);
    }
}

// RVA: 0x29E980 Offset: 0x29D580 VA: 0x1029E980
public static void __stop(int a) {
    if (Sound.player != null && a >= 0 && a < Sound.player.Length && Sound.player[a] != null)
    {
        AudioSource src = Sound.player[a].GetComponent<AudioSource>();
        if (src != null)
        {
            src.Stop();
        }
    }
}

// RVA: 0x29CDE0 Offset: 0x29B9E0 VA: 0x1029CDE0
static Sound() { }
}


