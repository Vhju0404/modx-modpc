// Class322SettingsScreen — MOD X - H TEAM (ModX_Game).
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


public class SoundMn
{
// Fields
public static bool IsDelAcc; // 0x0
public static SoundMn gIz; // 0x4
public static bool isSound = true; // 0x8
public static float volume = 0.5f; // 0xC
private static int MAX_VOLUME = 10; // 0x10
public static int AIR_SHIP; // 0x14
public static int RAIN = 1; // 0x18
public static int TAITAONANGLUONG = 2; // 0x1C
public static int GET_ITEM; // 0x20
public static int MOVE = 1; // 0x24
public static int LOW_PUNCH = 2; // 0x28
public static int LOW_KICK = 3; // 0x2C
public static int FLY = 4; // 0x30
public static int JUMP = 5; // 0x34
public static int PANEL_OPEN = 6; // 0x38
public static int BUTTON_CLOSE = 7; // 0x3C
public static int BUTTON_CLICK = 8; // 0x40
public static int MEDIUM_PUNCH = 9; // 0x44
public static int MEDIUM_KICK = 10; // 0x48
public static int PANEL_CLICK = 11; // 0x4C
public static int EAT_PEAN = 12; // 0x50
public static int OPEN_DIALOG = 13; // 0x54
public static int NORMAL_KAME = 14; // 0x58
public static int NAMEK_KAME = 15; // 0x5C
public static int XAYDA_KAME = 16; // 0x60
public static int EXPLODE_1 = 17; // 0x64
public static int EXPLODE_2 = 18; // 0x68
public static int TRAIDAT_KAME = 19; // 0x6C
public static int HP_UP = 20; // 0x70
public static int THAIDUONGHASAN = 21; // 0x74
public static int HOISINH = 22; // 0x78
public static int GONG = 23; // 0x7C
public static int KHICHAY = 24; // 0x80
public static int BIG_EXPLODE = 25; // 0x84
public static int NAMEK_LAZER = 26; // 0x88
public static int NAMEK_CHARGE = 27; // 0x8C
public static int RADAR_CLICK = 28; // 0x90
public static int RADAR_ITEM = 29; // 0x94
public static int FIREWORK = 30; // 0x98
public static int KAMEX10_0 = 31; // 0x9C
public static int KAMEX10_1 = 32; // 0xA0
public static int DESTROY_0 = 33; // 0xA4
public static int DESTROY_1 = 34; // 0xA8
public static int MAFUBA_0 = 35; // 0xAC
public static int MAFUBA_1 = 36; // 0xB0
public static int MAFUBA_2 = 37; // 0xB4
public static int DESTROY_2 = 38; // 0xB8
public int poolCount; // 0x8
public static int cout = 1; // 0xBC

// Methods

// RVA: 0x2A6AD0 Offset: 0x2A56D0 VA: 0x102A6AD0
public void playRainSound() {
    int var1;
  var1 = SoundMn.RAIN;
  if (Sound.isNotPlay == false) {
    Sound.playSoundBGLoop(var1, 0.01f);
  }
  return;
}

// RVA: 0x2A6120 Offset: 0x2A4D20 VA: 0x102A6120
public void getStrOption() {
    string mark = "[x]   ";
    string empty = "[  ]   ";
    string[] arr;
    if (!Main.isPC) {
        string analogText = (GameScr.platformType == 0 ? empty : mark) + (GameScr.platformType == 0 ? mResources.turnOnAnalog : mResources.turnOffAnalog);
        arr = new string[5];
        arr[0] = (Char.isPaintAura ? mark : empty) + mResources.aura_off.Trim();
        arr[1] = (Char.isPaintAura2 ? mark : empty) + mResources.aura_off_2.Trim();
        arr[2] = (GameCanvas.isPlaySound ? mark : empty) + mResources.turnOffSound;
        arr[3] = (GameCanvas.lowGraphic ? mark : empty) + mResources.cauhinhthap;
        arr[4] = analogText;
    }
    else {
        arr = new string[4];
        arr[0] = (Char.isPaintAura ? mark : empty) + mResources.aura_off.Trim();
        arr[1] = (Char.isPaintAura2 ? mark : empty) + mResources.aura_off_2.Trim();
        arr[2] = (GameCanvas.isPlaySound ? mark : empty) + mResources.turnOffSound;
        if (mGraphics.zoomLevel < 2) {
            arr[3] = empty + mResources.x2Screen;
        }
        else {
            arr[3] = mark + mResources.x1Screen;
        }
    }
    Panel.stringArray_lzj = arr;
}

// RVA: 0x2A8520 Offset: 0x2A7120 VA: 0x102A8520
public void HP_MPup() {
    int num1;
  num1 = SoundMn.BUTTON_CLOSE;
  Sound.play(Sound.l1 + num1, 0.5f);
  poolCount = poolCount + 1;
  return;
}

// RVA: 0x2A7970 Offset: 0x2A6570 VA: 0x102A7970
public void thaiduonghasan() {
    int num1;
  num1 = SoundMn.EXPLODE_1;
  Sound.play(Sound.l1 + num1, 0.5f);
  poolCount = poolCount + 1;
  return;
}

// RVA: 0x2A6A10 Offset: 0x2A5610 VA: 0x102A6A10
public void rain() {
    int num1;
  num1 = SoundMn.THAIDUONGHASAN;
  Sound.play(Sound.l1 + num1, 0.5f);
  poolCount = poolCount + 1;
  return;
}

// RVA: 0x2A6DE0 Offset: 0x2A59E0 VA: 0x102A6DE0
public void soundToolOption() {
    GameCanvas.isPlaySound = !GameCanvas.isPlaySound;
    if (!GameCanvas.isPlaySound) {
        SoundMn.GetInstance().charFly();
        StorageUtil.SaveValue("isPlaySound", 0);
        getStrOption();
        return;
    }
    SoundMn.GetInstance().mobKame(TileMap.mapID);
    StorageUtil.SaveValue("isPlaySound", 1);
    getStrOption();
}

// RVA: 0x2A8C00 Offset: 0x2A7800 VA: 0x102A8C00
public void chatVipToolOption() {
    int num1;
  num1 = SoundMn.RADAR_ITEM;
  Sound.play(Sound.l1 + num1, 0.5f);
  return;
}

// RVA: 0x2A8980 Offset: 0x2A7580 VA: 0x102A8980
public void backToLogin() {
    Socks5Session sess = (Socks5Session)(object)Socks5Session.GetInstance();
    if (sess != null) sess.Close();
    if (GameCanvas.panel != null) ((Panel)(object)GameCanvas.panel).closePanel();
    if (GameCanvas.loginScr != null) {
        GameCanvas.loginScr.doChangeTip();
        GameCanvas.loginScr.UpdateAlt();
    }
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public void soundOptionHook() { }

// RVA: 0x2A6850 Offset: 0x2A5450 VA: 0x102A6850
public void playHitSound(bool a, float b) {
    Char c = Char.GetChar();
    if (c != null && !c.me) {
        volume = volume * 0.5f;
    }
    int rand = Res.random_Am(0, 3);
    int soundId;
    if (!a) {
        soundId = rand == 0 ? LOW_PUNCH : MEDIUM_PUNCH;
    }
    else {
        soundId = rand == 0 ? LOW_KICK : MEDIUM_KICK;
    }
    Sound.play(Sound.l1 + soundId, 0.1f);
    poolCount = poolCount + 1;
}

// RVA: 0x2A7D30 Offset: 0x2A6930 VA: 0x102A7D30
public void playKameSound(int a) {
    int num1;
  num1 = SoundMn.XAYDA_KAME;
  if (a == 0xd) {
    num1 = SoundMn.NORMAL_KAME;
  }
  Sound.play(Sound.l1 + num1, 0.1f);
  poolCount = poolCount + 1;
  return;
}

// RVA: 0x2A71F0 Offset: 0x2A5DF0 VA: 0x102A71F0
public void analogToolOption() {
    if (!Main.isPC) {
        if (GameScr.platformType == 0) {
            GameScr.platformType = 1;
            StorageUtil.SaveValue("analog", GameScr.platformType);
        }
        else {
            GameScr.platformType = 0;
            StorageUtil.SaveValue("analog", GameScr.platformType);
        }
        GameScr.layoutSkillBar();
        getStrOption();
    }
}

// RVA: 0x2A80A0 Offset: 0x2A6CA0 VA: 0x102A80A0
public void CaseAnalog() {
    int num1;
  num1 = SoundMn.MOVE;
  Sound.play(Sound.l1 + num1, 0.1f);
  poolCount = poolCount + 1;
  return;
}

// RVA: 0x2A70D0 Offset: 0x2A5CD0 VA: 0x102A70D0
public void toggleAnalogMode() {
    if (GameScr.platformType == 0) {
        GameScr.platformType = 1;
        // Binary (0x102A70D0): "analog" is loaded in each branch (ldstr-loader
        // 0x1030E110 x2); the two SaveValue calls are merged by MSVC into one
        // shared call site (0x102A71BE), like analogToolOption.
        StorageUtil.SaveValue("analog", GameScr.platformType);
    }
    else {
        GameScr.platformType = 0;
        StorageUtil.SaveValue("analog", GameScr.platformType);
    }
    GameScr.layoutSkillBar();
    getStrOption();
}

// RVA: 0x2A7BB0 Offset: 0x2A67B0 VA: 0x102A7BB0
public void AuraToolOption() {
    int num1;
  num1 = SoundMn.NAMEK_LAZER;
  Sound.play(Sound.l1 + num1, 0.3f);
  poolCount = poolCount + 1;
  return;
}

// RVA: 0x2A83A0 Offset: 0x2A6FA0 VA: 0x102A83A0
public void AuraToolOption2() {
    int num1;
  num1 = SoundMn.BUTTON_CLICK;
  Sound.play(Sound.l1 + num1, 0.5f);
  poolCount = poolCount + 1;
  return;
}

// RVA: 0x2A5250 Offset: 0x2A3E50 VA: 0x102A5250
public static SoundMn GetInstance() {
    if (gIz == null) {
        gIz = new SoundMn();
    }
    return gIz;
}

// RVA: 0x2A8820 Offset: 0x2A7420 VA: 0x102A8820
public void HatToolOption() {
    Sound.stopAllz();
}

// RVA: 0x2A8A60 Offset: 0x2A7660 VA: 0x102A8A60
public void update() {
    poolCount = poolCount + 1;
    if (poolCount % 15 == 0) {
        Sound.play(Sound.l1 + TRAIDAT_KAME, 0.5f);
    }
}

// RVA: 0x2A5310 Offset: 0x2A3F10 VA: 0x102A5310
public void mobKame(int a) {
    int[] arr1 = new int[3];
    arr1[0] = AIR_SHIP;
    arr1[1] = RAIN;
    arr1[2] = TAITAONANGLUONG;
    int[] arr2 = new int[] { GET_ITEM, MOVE, LOW_PUNCH, LOW_KICK, FLY, JUMP, PANEL_OPEN, BUTTON_CLOSE, BUTTON_CLICK, MEDIUM_PUNCH, MEDIUM_KICK, PANEL_OPEN, EAT_PEAN, OPEN_DIALOG, NORMAL_KAME, NAMEK_KAME, XAYDA_KAME, EXPLODE_1, EXPLODE_2, TRAIDAT_KAME, HP_UP, THAIDUONGHASAN, HOISINH, GONG, KHICHAY, BIG_EXPLODE, NAMEK_LAZER, NAMEK_CHARGE, RADAR_CLICK, RADAR_ITEM, FIREWORK, KAMEX10_0, KAMEX10_1, DESTROY_0, DESTROY_1, MAFUBA_0, MAFUBA_1, MAFUBA_2, DESTROY_2 };
    Sound.LoadSounds(arr1, arr2);
}

// RVA: 0x2A6C60 Offset: 0x2A5860 VA: 0x102A6C60
public void charFall() {
    int num1;
  num1 = SoundMn.GONG;
  Sound.play(Sound.l1 + num1, 0.2f);
  poolCount = poolCount + 1;
  return;
}

// RVA: 0x2A57F0 Offset: 0x2A43F0 VA: 0x102A57F0
public void charJump() {
    // Binary (VA 0x102A57F0, sweep round 4 finding 4f): builds the options-menu
    // string array (plays no jump sound despite the name; do not rename).
    // loginScr null / isLogin2==0 / taskMaint.id<2 -> 9-string; else 10-string
    // (+REGISTOPROTECT). flagDefaultRx -> insert pet at [3]. IsDelAcc -> append delacc.
    // Binary (VA 0x102A57F0): Char.GetChar() is called fresh 4x (taskMaint
    // null-check 0x102A58B4, taskMaint.id 0x102A58E7, flagDefaultRx in each
    // rebuild branch 0x102A5A6B / 0x102A5D8F); the rebuilds live inside each
    // branch and store to Panel.stringArray_lzi directly (no Length check,
    // no single store at the end); IsDelAcc reads Panel.stringArray_lzi.
    Char me = Char.GetChar();
    if (GameCanvas.loginScr == null || !GameCanvas.loginScr.isLogin2 || me == null || me.taskMaint == null || me.taskMaint.id < 2)
    {
        Panel.stringArray_lzi = new string[] { mResources.radaCard, mResources.quayso, mResources.gameInfo, mResources.change_flag, mResources.change_zone, mResources.chat_world, mResources.account, mResources.option, mResources.change_account };
        if (me != null && me.flagDefaultRx)
        {
            Panel.stringArray_lzi = new string[] { mResources.radaCard, mResources.quayso, mResources.gameInfo, mResources.pet, mResources.change_flag, mResources.change_zone, mResources.chat_world, mResources.account, mResources.option, mResources.change_account };
        }
    }
    else
    {
        Panel.stringArray_lzi = new string[] { mResources.radaCard, mResources.quayso, mResources.gameInfo, mResources.change_flag, mResources.change_zone, mResources.chat_world, mResources.account, mResources.option, mResources.change_account, mResources.REGISTOPROTECT };
        if (me.flagDefaultRx)
        {
            Panel.stringArray_lzi = new string[] { mResources.radaCard, mResources.quayso, mResources.gameInfo, mResources.pet, mResources.change_flag, mResources.change_zone, mResources.chat_world, mResources.account, mResources.option, mResources.change_account, mResources.REGISTOPROTECT };
        }
    }
    if (SoundMn.IsDelAcc)
    {
        string[] arr2 = new string[Panel.stringArray_lzi.Length + 1];
        for (int i = 0; i < Panel.stringArray_lzi.Length; i++)
        {
            arr2[i] = Panel.stringArray_lzi[i];
        }
        arr2[Panel.stringArray_lzi.Length] = mResources.delacc;
        Panel.stringArray_lzi = arr2;
    }
}

// RVA: 0x2A8460 Offset: 0x2A7060 VA: 0x102A8460
public void panelOpen() {
    int num1;
  num1 = SoundMn.FLY;
  Sound.play(Sound.l1 + num1, 0.2f);
  poolCount = poolCount + 1;
  return;
}

// RVA: 0x2A82E0 Offset: 0x2A6EE0 VA: 0x102A82E0
public void buttonClose() {
    int num1;
  num1 = SoundMn.BUTTON_CLOSE;
  Sound.play(Sound.l1 + num1, 0.5f);
  poolCount = poolCount + 1;
  return;
}

// RVA: 0x2A6BA0 Offset: 0x2A57A0 VA: 0x102A6BA0
public void buttonClick() {
    int num1;
  num1 = SoundMn.NAMEK_CHARGE;
  Sound.play(Sound.l1 + num1, 0.3f);
  poolCount = poolCount + 1;
  return;
}

// RVA: 0x2A85E0 Offset: 0x2A71E0 VA: 0x102A85E0
public void stopMove() {
    int num1;
  num1 = SoundMn.PANEL_CLICK;
  Sound.play(Sound.l1 + num1, 0.5f);
  poolCount = poolCount + 1;
  return;
}

// RVA: 0x2A7650 Offset: 0x2A6250 VA: 0x102A7650
public void charFly() {
    Sound.stopAll = true;
    Sound.stopAllz();
}

// RVA: 0x2A67A0 Offset: 0x2A53A0 VA: 0x102A67A0
public void stopFly() {
    int num1;
  num1 = SoundMn.HP_UP;
  Sound.play(Sound.l1 + num1, 0.5f);
  return;
}

// RVA: 0x2A7AF0 Offset: 0x2A66F0 VA: 0x102A7AF0
public void openMenu() {
    int num1;
  num1 = SoundMn.NAMEK_KAME;
  Sound.play(Sound.l1 + num1, 0.3f);
  poolCount = poolCount + 1;
  return;
}

// RVA: 0x2A7450 Offset: 0x2A6050 VA: 0x102A7450
public void panelClick() {
    if (!Char.isPaintAura) {
        StorageUtil.SaveValue("isPaintAura", 1);
        Char.isPaintAura = true;
    }
    else {
        StorageUtil.SaveValue("isPaintAura", 0);
        Char.isPaintAura = false;
    }
    getStrOption();
}

// RVA: 0x2A8220 Offset: 0x2A6E20 VA: 0x102A8220
public void eatPeans() {
    int num1;
  num1 = SoundMn.PANEL_OPEN;
  Sound.play(Sound.l1 + num1, 0.5f);
  poolCount = poolCount + 1;
  return;
}

// RVA: 0x2A7350 Offset: 0x2A5F50 VA: 0x102A7350
public void openDialog() {
    if (!GameCanvas.lowGraphic) {
        StorageUtil.SaveValue("lowGraphic", 1);
    }
    else {
        StorageUtil.SaveValue("lowGraphic", 0);
    }
    GameCanvas.startOK(mResources.plsRestartGame, 0x22b5, null);
    getStrOption();
}

// RVA: 0x2A8760 Offset: 0x2A7360 VA: 0x102A8760
public void hoisinh() {
    int num1;
  num1 = SoundMn.HOISINH;
  Sound.play(Sound.l1 + num1, 0.5f);
  poolCount = poolCount + 1;
  return;
}

// RVA: 0x2A86A0 Offset: 0x2A72A0 VA: 0x102A86A0
public void taitao() {
    int num1;
  num1 = SoundMn.EAT_PEAN;
  Sound.play(Sound.l1 + num1, 0.5f);
  poolCount = poolCount + 1;
  return;
}

// RVA: 0x2A7A30 Offset: 0x2A6630 VA: 0x102A7A30
public void taitaoPause() {
    int num1;
  num1 = SoundMn.TRAIDAT_KAME;
  Sound.play(Sound.l1 + num1, 1f);
  poolCount = poolCount + 1;
  return;
}

// RVA: 0x2A4F70 Offset: 0x2A3B70 VA: 0x102A4F70
static SoundMn() { }

// RVA: 0x2A8CC0 Offset: 0x2A78C0 VA: 0x102A8CC0
public static void playSoundById(int a, int b, int c, float d) {
  Sound.play(Sound.l1 + c, d);
  return;
}

// RVA: 0x2A8B40 Offset: 0x2A7740 VA: 0x102A8B40
public void airShip() {
    int num1;
  num1 = SoundMn.RADAR_CLICK;
  Sound.play(Sound.l1 + num1, 0.5f);
  return;
}

// RVA: 0x2A7550 Offset: 0x2A6150 VA: 0x102A7550
public void pauseAirShip() {
    if (!Char.isPaintAura2) {
        StorageUtil.SaveValue("isPaintAura2", 1);
        Char.isPaintAura2 = true;
    }
    else {
        StorageUtil.SaveValue("isPaintAura2", 0);
        Char.isPaintAura2 = false;
    }
    getStrOption();
}

// RVA: 0x2A7C70 Offset: 0x2A6870 VA: 0x102A7C70
public void resumeAirShip() {
    int num1;
  num1 = SoundMn.XAYDA_KAME;
  Sound.play(Sound.l1 + num1, 0.3f);
  poolCount = poolCount + 1;
  return;
}

// RVA: 0x2A8160 Offset: 0x2A6D60 VA: 0x102A8160
public void stopAll() {
    int num1;
  num1 = SoundMn.MOVE;
  Sound.play(Sound.l1 + num1, 0.2f);
  poolCount = poolCount + 1;
  return;
}

// RVA: 0x2A6D20 Offset: 0x2A5920 VA: 0x102A6D20
public void backToRegister() {
    int num1;
  num1 = SoundMn.GET_ITEM;
  Sound.play(Sound.l1 + num1, 0.3f);
  poolCount = poolCount + 1;
  return;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public void newKame() {
  return;
}

// RVA: 0x2A77F0 Offset: 0x2A63F0 VA: 0x102A77F0
public void radarClick() {
    int num1;
  num1 = SoundMn.BIG_EXPLODE;
  Sound.play(Sound.l1 + num1, 0.5f);
  poolCount = poolCount + 1;
  return;
}

// RVA: 0x2A7FA0 Offset: 0x2A6BA0 VA: 0x102A7FA0
public void playKiSound(float a) {
    bool flag3;
    int num1;
    uint var2;
  var2 = (uint)(GameCanvas.gameTick & unchecked((int)0x80000007));
  flag3 = var2 == 0;
  if ((int)var2 < 0) {
    flag3 = (var2 - 1 | unchecked((int)0xfffffff8)) == unchecked((int)0xffffffff);
  }
  if (flag3) {
    num1 = SoundMn.KHICHAY;
    Sound.play(Sound.l1 + num1, 0.2f);
    poolCount = poolCount + 1;
  }
  return;
}

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public SoundMn() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}

// RVA: 0x2A7E10 Offset: 0x2A6A10 VA: 0x102A7E10
public void playMoveSound(float a) {
    Char c = Char.GetChar();
    float volume_arg = a;
    if (c != null && !c.me) {
        volume = volume * 0.5f;
        if (a <= 0f) {
            volume_arg = 0.01f;
        }
    }
    if (GameCanvas.gameTick % 8 == 0) {
        Sound.play(Sound.l1 + MOVE, volume_arg);
        poolCount = poolCount + 1;
    }
}

// RVA: 0x2A78B0 Offset: 0x2A64B0 VA: 0x102A78B0
public void radarItem() {
    int num1;
  num1 = SoundMn.EXPLODE_1;
  Sound.play(Sound.l1 + num1, 0.5f);
  poolCount = poolCount + 1;
  return;
}
}


