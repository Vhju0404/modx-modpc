// LanguageText — MOD X - H TEAM (ModX_Game).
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


public class mResources
{
// Fields
public static string chooseDefaultsv = string.Empty; // 0x0
public static string winLose = string.Empty; // 0x4
public static string learnSkill = string.Empty; // 0x8
public static string updSkill = string.Empty; // 0xC
public static string proficiency = string.Empty; // 0x10
public static string delacc = string.Empty; // 0x14
public static string notiINAPP = string.Empty; // 0x18
public static string notiRuby = string.Empty; // 0x1C
public static string equip = string.Empty; // 0x20
public static string unlock = string.Empty; // 0x24
public static string radaCard = string.Empty; // 0x28
public static string not_enough_money_1 = string.Empty; // 0x2C
public static string napngoc = string.Empty; // 0x30
public static string functionMaintain1 = string.Empty; // 0x34
public static string tang; // 0x38
public static string kquaVongQuay; // 0x3C
public static string useGem; // 0x40
public static string autoFunction; // 0x44
public static string choitiep; // 0x48
public static string attack; // 0x4C
public static string defend; // 0x50
public static string follow; // 0x54
public static string status; // 0x58
public static string gohome; // 0x5C
public static string pet; // 0x60
public static string maychutathoacmatsong; // 0x64
public static string cauhinhthap; // 0x68
public static string cauhinhcao; // 0x6C
public static string combineSpell; // 0x70
public static string combineFail; // 0x74
public static string combineSuccess; // 0x78
public static string turnOnAnalog; // 0x7C
public static string turnOffAnalog; // 0x80
public static string analog; // 0x84
public static string inventory_Pass; // 0x88
public static string input_Inventory_Pass; // 0x8C
public static string input_Inventory_Pass_wrong = string.Empty; // 0x90
public static string REGISTOPROTECT = string.Empty; // 0x94
public static string turnOnSound = string.Empty; // 0x98
public static string turnOffSound = string.Empty; // 0x9C
public static string REGISTERING = string.Empty; // 0xA0
public static string SENDINGMSG = string.Empty; // 0xA4
public static string SENTMSG = string.Empty; // 0xA8
public static string NOSENDMSG = string.Empty; // 0xAC
public static string sendMsgSuccess = string.Empty; // 0xB0
public static string cannotSendMsg = string.Empty; // 0xB4
public static string sendGuessMsgSuccess = string.Empty; // 0xB8
public static string sendMsgFail = string.Empty; // 0xBC
public static string ALERT_PRIVATE_PASS_1 = string.Empty; // 0xC0
public static string ALERT_PRIVATE_PASS_2 = string.Empty; // 0xC4
public static string INPUT_PRIVATE_PASS = string.Empty; // 0xC8
public static string change_account = string.Empty; // 0xCC
public static string alreadyHadAccount1 = string.Empty; // 0xD0
public static string alreadyHadAccount2 = string.Empty; // 0xD4
public static string userBlank = string.Empty; // 0xD8
public static string passwordBlank = string.Empty; // 0xDC
public static string accTooShort = string.Empty; // 0xE0
public static string phoneInvalid = string.Empty; // 0xE4
public static string emailInvalid = string.Empty; // 0xE8
public static string registerNewAcc = string.Empty; // 0xEC
public static string selectServer = string.Empty; // 0xF0
public static string selectServer2 = string.Empty; // 0xF4
public static string forgetPass = string.Empty; // 0xF8
public static string password = string.Empty; // 0xFC
public static string[] stringArray_lba = new string[] { string.Empty, string.Empty }; // 0x100
public static string msg = string.Empty; // 0x104
public static string[] stringArray_lbc = new string[] { string.Empty, string.Empty }; // 0x108
public static string no_msg = string.Empty; // 0x10C
public static string cancelAccountProtection = string.Empty; // 0x110
public static string plsCheckAcc = string.Empty; // 0x114
public static string phone = string.Empty; // 0x118
public static string email = string.Empty; // 0x11C
public static string acc = string.Empty; // 0x120
public static string pwd = string.Empty; // 0x124
public static string goToWebForPassword = string.Empty; // 0x128
public static string dragon_ball = string.Empty; // 0x12C
public static string character = string.Empty; // 0x130
public static string account = string.Empty; // 0x134
public static string account_server = string.Empty; // 0x138
public static string char_name_blank = string.Empty; // 0x13C
public static string char_name_short = string.Empty; // 0x140
public static string char_name_long = string.Empty; // 0x144
public static string changeNameChar = string.Empty; // 0x148
public static string char_name = string.Empty; // 0x14C
public static string login = string.Empty; // 0x150
public static string login2 = string.Empty; // 0x154
public static string register = string.Empty; // 0x158
public static string WAIT = string.Empty; // 0x15C
public static string PLEASEWAIT = string.Empty; // 0x160
public static string CONNECTING = string.Empty; // 0x164
public static string LOGGING = string.Empty; // 0x168
public static string LOADING = string.Empty; // 0x16C
public static string downloading_data = string.Empty; // 0x170
public static string select_server = string.Empty; // 0x174
public static string pls_restart_game_error = string.Empty; // 0x178
public static string pls_restart_game_error2 = string.Empty; // 0x17C
public static string lost_connection = string.Empty; // 0x180
public static string check_3G = string.Empty; // 0x184
public static string UPDATE = string.Empty; // 0x188
public static string change_zone = string.Empty; // 0x18C
public static string select_zone = string.Empty; // 0x190
public static string website = string.Empty; // 0x194
public static string server = string.Empty; // 0x198
public static string planet = string.Empty; // 0x19C
public static string[] stringArray_lco = new string[] { string.Empty, string.Empty, string.Empty, string.Empty, string.Empty }; // 0x1A0
public static string[] stringArray_lcp = new string[] { string.Empty, string.Empty, string.Empty }; // 0x1A4
public static string[] stringArray_lcq = new string[] { string.Empty, string.Empty, string.Empty }; // 0x1A8
public static string[] stringArray_lcr = new string[] { string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty }; // 0x1AC
public static string[][] stringArrayArray_lcs = new string[4][] { new string[] { string.Empty, string.Empty }, new string[] { string.Empty, string.Empty }, new string[] { string.Empty, string.Empty }, new string[] { string.Empty, string.Empty } }; // 0x1B0
public static string[][] stringArrayArray_lct = new string[5][] { new string[] { string.Empty, string.Empty }, new string[] { string.Empty, string.Empty }, new string[] { string.Empty, string.Empty }, new string[] { string.Empty, string.Empty }, new string[] { string.Empty, string.Empty } }; // 0x1B4
public static string[][] stringArrayArray_lcu = new string[2][] { new string[] { string.Empty, string.Empty }, new string[] { string.Empty, string.Empty } }; // 0x1B8
public static string[][] stringArrayArray_lcv = new string[1][] { new string[] { string.Empty, string.Empty } }; // 0x1BC
public static string[] stringArray_lcw = new string[] { string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty }; // 0x1C0
public static string[] stringArray_lcx = new string[] { string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty }; // 0x1C4
public static string SKILL_FAIL = string.Empty; // 0x1C8
public static string HP_EMPTY = string.Empty; // 0x1CC
public static string ZONE_HERE = string.Empty; // 0x1D0
public static string[] stringArray_ldb = new string[] { " ", string.Empty, string.Empty, string.Empty }; // 0x1D4
public static string[] stringArray_ldc = new string[] { string.Empty, string.Empty, string.Empty, string.Empty }; // 0x1D8
public static string[] stringArray_ldd = new string[] { string.Empty, string.Empty, string.Empty }; // 0x1DC
public static string[] stringArray_lde = new string[] { string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty }; // 0x1E0
public static string TASK_INPUT_CLASS = string.Empty; // 0x1E4
public static string SERI_NUM = string.Empty; // 0x1E8
public static string CARD_CODE = string.Empty; // 0x1EC
public static string pay_card = string.Empty; // 0x1F0
public static string pay_card2 = string.Empty; // 0x1F4
public static string serial_blank = string.Empty; // 0x1F8
public static string card_code_blank = string.Empty; // 0x1FC
public static string billion = string.Empty; // 0x200
public static string million = string.Empty; // 0x204
public static string MENU = string.Empty; // 0x208
public static string CLOSE = string.Empty; // 0x20C
public static string ON = string.Empty; // 0x210
public static string OFF = string.Empty; // 0x214
public static string ENABLE = string.Empty; // 0x218
public static string DELETE = string.Empty; // 0x21C
public static string VIEW = string.Empty; // 0x220
public static string CONTINUE = string.Empty; // 0x224
public static string NEXTSTEP = string.Empty; // 0x228
public static string USE = string.Empty; // 0x22C
public static string SORT = string.Empty; // 0x230
public static string YES = string.Empty; // 0x234
public static string NO = string.Empty; // 0x238
public static string EXIT = string.Empty; // 0x23C
public static string CHAT = string.Empty; // 0x240
public static string REVENGE = string.Empty; // 0x244
public static string OK = string.Empty; // 0x248
public static string retry = string.Empty; // 0x24C
public static string uncheck = string.Empty; // 0x250
public static string remember = string.Empty; // 0x254
public static string ACCEPT = string.Empty; // 0x258
public static string CANCEL = string.Empty; // 0x25C
public static string SELECT = string.Empty; // 0x260
public static string enter = string.Empty; // 0x264
public static string open_link = string.Empty; // 0x268
public static string DOYOUWANTEXIT = string.Empty; // 0x26C
public static string NEWCHAR = string.Empty; // 0x270
public static string BACK = string.Empty; // 0x274
public static string LOCKED = string.Empty; // 0x278
public static string KILL = string.Empty; // 0x27C
public static string KILLBOSS = string.Empty; // 0x280
public static string NOLOCK = string.Empty; // 0x284
public static string XU = string.Empty; // 0x288
public static string LUONG = string.Empty; // 0x28C
public static string RUBY = string.Empty; // 0x290
public static string PK_NOW = string.Empty; // 0x294
public static string CUU_SAT = string.Empty; // 0x298
public static string NOT_ENOUGH_MP = string.Empty; // 0x29C
public static string you_receive = string.Empty; // 0x2A0
public static string MONTH = string.Empty; // 0x2A4
public static string WEEK = string.Empty; // 0x2A8
public static string DAY = string.Empty; // 0x2AC
public static string HOUR = string.Empty; // 0x2B0
public static string SECOND = string.Empty; // 0x2B4
public static string MINUTE = string.Empty; // 0x2B8
public static string LEARN_SKILL = string.Empty; // 0x2BC
public static string rank = string.Empty; // 0x2C0
public static string active_point = string.Empty; // 0x2C4
public static string friend = string.Empty; // 0x2C8
public static string enemy = string.Empty; // 0x2CC
public static string no_friend = string.Empty; // 0x2D0
public static string chat_world = string.Empty; // 0x2D4
public static string change_flag = string.Empty; // 0x2D8
public static string gameInfo = string.Empty; // 0x2DC
public static string quayso = string.Empty; // 0x2E0
public static string option = string.Empty; // 0x2E4
public static string high = string.Empty; // 0x2E8
public static string medium = string.Empty; // 0x2EC
public static string low = string.Empty; // 0x2F0
public static string increase_vga = string.Empty; // 0x2F4
public static string decrease_vga = string.Empty; // 0x2F8
public static string serverchat_off = string.Empty; // 0x2FC
public static string serverchat_on = string.Empty; // 0x300
public static string x2Screen = string.Empty; // 0x304
public static string x1Screen = string.Empty; // 0x308
public static string changeSizeScreen = string.Empty; // 0x30C
public static string aura_off = string.Empty; // 0x310
public static string aura_on = string.Empty; // 0x314
public static string aura_off_2 = string.Empty; // 0x318
public static string aura_on_2 = string.Empty; // 0x31C
public static string hat_off = string.Empty; // 0x320
public static string hat_on = string.Empty; // 0x324
public static string chest = string.Empty; // 0x328
public static string[] stringArray_lgl = new string[] { string.Empty, string.Empty }; // 0x32C
public static string[] stringArray_lgm = new string[] { string.Empty, string.Empty }; // 0x330
public static string[] stringArray_lgn = new string[] { string.Empty, string.Empty }; // 0x334
public static string[] stringArray_lgo = new string[] { string.Empty, string.Empty }; // 0x338
public static string[] stringArray_lgp = new string[] { string.Empty, string.Empty }; // 0x33C
public static string[] stringArray_lgq = new string[] { string.Empty, string.Empty }; // 0x340
public static string[] stringArray_lgr = new string[] { string.Empty, string.Empty }; // 0x344
public static string zone = string.Empty; // 0x348
public static string map = string.Empty; // 0x34C
public static string item_receive2 = string.Empty; // 0x350
public static string item = string.Empty; // 0x354
public static string give_upper = string.Empty; // 0x358
public static string receive_upper = string.Empty; // 0x35C
public static string receive_all = string.Empty; // 0x360
public static string no_map = string.Empty; // 0x364
public static string go_to_quest = string.Empty; // 0x368
public static string from_earth = string.Empty; // 0x36C
public static string from_namec = string.Empty; // 0x370
public static string from_sayda = string.Empty; // 0x374
public static string expire = string.Empty; // 0x378
public static string pow_request = string.Empty; // 0x37C
public static string your_pow = string.Empty; // 0x380
public static string used = string.Empty; // 0x384
public static string place = string.Empty; // 0x388
public static string FOREVER = string.Empty; // 0x38C
public static string NOUPGRADE = string.Empty; // 0x390
public static string NOTUPGRADE = string.Empty; // 0x394
public static string UPGRADE = string.Empty; // 0x398
public static string UPGRADING = string.Empty; // 0x39C
public static string make_shortcut = string.Empty; // 0x3A0
public static string into_place = string.Empty; // 0x3A4
public static string move_to_chest = string.Empty; // 0x3A8
public static string move_to_chest2 = string.Empty; // 0x3AC
public static string press_chat_querty = string.Empty; // 0x3B0
public static string press_chat = string.Empty; // 0x3B4
public static string saying = string.Empty; // 0x3B8
public static string miss = string.Empty; // 0x3BC
public static string donate = string.Empty; // 0x3C0
public static string receive = string.Empty; // 0x3C4
public static string press_twice = string.Empty; // 0x3C8
public static string can_harvest = string.Empty; // 0x3CC
public static string do_accept_qwerty = string.Empty; // 0x3D0
public static string do_accept = string.Empty; // 0x3D4
public static string plsRestartGame = string.Empty; // 0x3D8
public static string is_online = string.Empty; // 0x3DC
public static string is_offline = string.Empty; // 0x3E0
public static string make_friend = string.Empty; // 0x3E4
public static string chat_player = string.Empty; // 0x3E8
public static string chat_with = string.Empty; // 0x3EC
public static string clan_capsuledonate = string.Empty; // 0x3F0
public static string clan_capsuleself = string.Empty; // 0x3F4
public static string clan_point = string.Empty; // 0x3F8
public static string give_pea = string.Empty; // 0x3FC
public static string receive_pea = string.Empty; // 0x400
public static string request_pea = string.Empty; // 0x404
public static string time = string.Empty; // 0x408
public static string received = string.Empty; // 0x40C
public static string power = string.Empty; // 0x410
public static string join_date = string.Empty; // 0x414
public static string clan_leader = string.Empty; // 0x418
public static string clan_coleader = string.Empty; // 0x41C
public static string power_point = string.Empty; // 0x420
public static string member = string.Empty; // 0x424
public static string[] stringArray_lix = new string[] { string.Empty, string.Empty }; // 0x428
public static string[] stringArray_liy = new string[] { string.Empty, string.Empty }; // 0x42C
public static string[] stringArray_liz = new string[] { string.Empty, string.Empty }; // 0x430
public static string[] stringArray_lja = new string[] { string.Empty, string.Empty }; // 0x434
public static string[] stringArray_ljb = new string[] { string.Empty, string.Empty }; // 0x438
public static string[] stringArray_ljc = new string[] { string.Empty }; // 0x43C
public static string[] stringArray_ljd = new string[] { string.Empty }; // 0x440
public static string[] stringArray_lje = new string[] { string.Empty, string.Empty }; // 0x444
public static string level = string.Empty; // 0x448
public static string clan_birthday = string.Empty; // 0x44C
public static string clan_list = string.Empty; // 0x450
public static string create = string.Empty; // 0x454
public static string find = string.Empty; // 0x458
public static string leave = string.Empty; // 0x45C
public static string not_join_clan = string.Empty; // 0x460
public static string[] stringArray_ljm = new string[] { string.Empty, string.Empty, string.Empty, string.Empty, string.Empty }; // 0x464
public static string input_clan_name = string.Empty; // 0x468
public static string clan_name = string.Empty; // 0x46C
public static string chat_clan = string.Empty; // 0x470
public static string input_clan_name_to_create = string.Empty; // 0x474
public static string input_clan_slogan = string.Empty; // 0x478
public static string do_u_want_join_clan = string.Empty; // 0x47C
public static string select_clan_icon = string.Empty; // 0x480
public static string request_join_clan = string.Empty; // 0x484
public static string view_clan_member = string.Empty; // 0x488
public static string create_clan_co_leader = string.Empty; // 0x48C
public static string create_clan_leader = string.Empty; // 0x490
public static string disable_clan_mastership = string.Empty; // 0x494
public static string kick_clan_mem = string.Empty; // 0x498
public static string clan_name_blank = string.Empty; // 0x49C
public static string clan_slogan_blank = string.Empty; // 0x4A0
public static string cannot_find_clan = string.Empty; // 0x4A4
public static string ago = string.Empty; // 0x4A8
public static string findingClan = string.Empty; // 0x4AC
public static string trade = string.Empty; // 0x4B0
public static string not_lock_trade = string.Empty; // 0x4B4
public static string not_lock_trade_upper = string.Empty; // 0x4B8
public static string locked_trade = string.Empty; // 0x4BC
public static string locked_trade_upper = string.Empty; // 0x4C0
public static string lock_trade = string.Empty; // 0x4C4
public static string wait_opp_lock_trade = string.Empty; // 0x4C8
public static string press_done = string.Empty; // 0x4CC
public static string THROW = string.Empty; // 0x4D0
public static string SPLIT = string.Empty; // 0x4D4
public static string done = string.Empty; // 0x4D8
public static string opponent = string.Empty; // 0x4DC
public static string you = string.Empty; // 0x4E0
public static string mlock = string.Empty; // 0x4E4
public static string money_trade = string.Empty; // 0x4E8
public static string GETOUT = string.Empty; // 0x4EC
public static string MOVEOUT = string.Empty; // 0x4F0
public static string MOVEFORPET = string.Empty; // 0x4F4
public static string GETOUTMONEY = string.Empty; // 0x4F8
public static string GETINMONEY = string.Empty; // 0x4FC
public static string SENDMONEY = string.Empty; // 0x500
public static string GETIN = string.Empty; // 0x504
public static string SALE = string.Empty; // 0x508
public static string SALES = string.Empty; // 0x50C
public static string SALEALL = string.Empty; // 0x510
public static string BUY = string.Empty; // 0x514
public static string BUYS = string.Empty; // 0x518
public static string input_money_to_trade = string.Empty; // 0x51C
public static string input_money = string.Empty; // 0x520
public static string input_money_wrong = string.Empty; // 0x524
public static string not_enough_money = string.Empty; // 0x528
public static string input_quantity_to_trade = string.Empty; // 0x52C
public static string input_quantity = string.Empty; // 0x530
public static string input_quantity_wrong = string.Empty; // 0x534
public static string already_has_item = string.Empty; // 0x538
public static string unlock_item_to_trade = string.Empty; // 0x53C
public static string root = string.Empty; // 0x540
public static string need = string.Empty; // 0x544
public static string need_upper = string.Empty; // 0x548
public static string free = string.Empty; // 0x54C
public static string free1 = string.Empty; // 0x550
public static string free2 = string.Empty; // 0x554
public static string select_item = string.Empty; // 0x558
public static string random = string.Empty; // 0x55C
public static string say_hello = string.Empty; // 0x560
public static string say_wat_do_u_want_to_buy = string.Empty; // 0x564
public static string say_wat_do_u_want_to_buy2 = string.Empty; // 0x568
public static string do_u_sure_to_trade = string.Empty; // 0x56C
public static string learn_with = string.Empty; // 0x570
public static string buy_with = string.Empty; // 0x574
public static string can_not_do_when_die = string.Empty; // 0x578
public static string use_for_combine = string.Empty; // 0x57C
public static string use_for_trade = string.Empty; // 0x580
public static string not_enough_luong_world_channel = string.Empty; // 0x584
public static string world_channel_5_luong = string.Empty; // 0x588
public static string want_to_trade = string.Empty; // 0x58C
public static string hasJustUpgrade1 = string.Empty; // 0x590
public static string hasJustUpgrade2 = string.Empty; // 0x594
public static string potential_to_learn = string.Empty; // 0x598
public static string potential_point = string.Empty; // 0x59C
public static string achievement_point = string.Empty; // 0x5A0
public static string increase = string.Empty; // 0x5A4
public static string increase_upper = string.Empty; // 0x5A8
public static string not_enough_potential_point1 = string.Empty; // 0x5AC
public static string not_enough_potential_point2 = string.Empty; // 0x5B0
public static string use_potential_point_for1 = string.Empty; // 0x5B4
public static string use_potential_point_for2 = string.Empty; // 0x5B8
public static string for_HP = string.Empty; // 0x5BC
public static string for_KI = string.Empty; // 0x5C0
public static string for_hit_point = string.Empty; // 0x5C4
public static string for_armor = string.Empty; // 0x5C8
public static string for_crit = string.Empty; // 0x5CC
public static string can_buy_from_Uron1 = string.Empty; // 0x5D0
public static string can_buy_from_Uron2 = string.Empty; // 0x5D4
public static string can_buy_from_Uron3 = string.Empty; // 0x5D8
public static string critdame = string.Empty; // 0x5DC
public static string giamsatthuong = string.Empty; // 0x5E0
public static string HP = string.Empty; // 0x5E4
public static string KI = string.Empty; // 0x5E8
public static string hit_point = string.Empty; // 0x5EC
public static string armor = string.Empty; // 0x5F0
public static string vitality = string.Empty; // 0x5F4
public static string critical = string.Empty; // 0x5F8
public static string cap_do = string.Empty; // 0x5FC
public static string KI_consume = string.Empty; // 0x600
public static string cooldown = string.Empty; // 0x604
public static string milisecond = string.Empty; // 0x608
public static string max_level_reach = string.Empty; // 0x60C
public static string next_level_require = string.Empty; // 0x610
public static string potential = string.Empty; // 0x614
public static string not_learn = string.Empty; // 0x618
public static string learn_require = string.Empty; // 0x61C
public static string learn = string.Empty; // 0x620
public static string to_gain_20hp = string.Empty; // 0x624
public static string to_gain_20mp = string.Empty; // 0x628
public static string to_gain_1pow = string.Empty; // 0x62C
public static string[][] stringArrayArray_lnx = new string[3][] { new string[] { string.Empty, string.Empty, string.Empty }, new string[] { string.Empty, string.Empty, string.Empty }, new string[] { string.Empty, string.Empty, string.Empty } }; // 0x630
public static string hp_ki_full = string.Empty; // 0x634
public static string quest_place = string.Empty; // 0x638
public static string no_mission = string.Empty; // 0x63C
public static string reward_mission = string.Empty; // 0x640
public static string achievement_mission = string.Empty; // 0x644
public static string trangbi = string.Empty; // 0x648
public static string wat_do_u_want = string.Empty; // 0x64C
public static string off = string.Empty; // 0x650
public static string on = string.Empty; // 0x654
public static string select_map = string.Empty; // 0x658
public static string offPlease = string.Empty; // 0x65C
public static string onPlease = string.Empty; // 0x660
public static sbyte INDONESIA; // 0x664
public static string choigame; // 0x668
public static string no_enemy = string.Empty; // 0x66C
public static string kigui; // 0x670
public static string kiguiXu; // 0x674
public static string kiguiLuong; // 0x678
public static string kiguiXuchat; // 0x67C
public static string kiguiLuongchat; // 0x680
public static string huykigui; // 0x684
public static string nhantien; // 0x688
public static string dangban; // 0x68C
public static string daban; // 0x690
public static string num; // 0x694
public static string upTop; // 0x698
public static string page; // 0x69C
public static string getDown; // 0x6A0
public static string getUp; // 0x6A4
public static string notYetSell; // 0x6A8
public static string charger; // 0x6AC
public static string finishBomong; // 0x6B0
public static string note; // 0x6B4
public static string regNote; // 0x6B8
public static string remain; // 0x6BC
public static string faster; // 0x6C0
public static string fasterQuestion; // 0x6C4
public static string chuacotaikhoan; // 0x6C8
public static string taidulieudechoi; // 0x6CC
public static string huy; // 0x6D0
public static string taidulieu; // 0x6D4
public static string xoadulieu; // 0x6D8
public static string deletaDataNote; // 0x6DC
public static string playNew; // 0x6E0
public static string playAcc; // 0x6E4
public static string vuilongnhapduthongtin; // 0x6E8
public static string not_register_yet = string.Empty; // 0x6EC
public static string nhanngoc; // 0x6F0
public static string fusion; // 0x6F4
public static string sure_fusion; // 0x6F8
public static string fusionForever; // 0x6FC
public static string xinchucmung; // 0x700
public static string den; // 0x704
public static string nhatvatpham; // 0x708
public static string confirmChangeServer; // 0x70C
public static string cauhinhthuong; // 0x710
public static string countDown_waitingroom; // 0x714
public static string potential_to_learn_tuyetKi = string.Empty; // 0x718

// Methods

// RVA: 0x205450 Offset: 0x204050 VA: 0x10205450
static mResources() { }

// RVA: 0x20AF90 Offset: 0x209B90 VA: 0x1020AF90
public static void loadLanguague(sbyte a) {
    INDONESIA = a;
    if (a == 0)
    {
        LoginScr.imgTitle = GameCanvas.LoadImage("/mainImage/logo1.png");
        VietnameseResources.InitStrings();
        ServerListScreen.linkweb = "http://ngocrongonline.com";
    }
    else if (a == 1)
    {
        LoginScr.imgTitle = GameCanvas.LoadImage("/mainImage/logo1E.png");
        T2.load();
        ServerListScreen.linkweb = "http://world.teamobi.com";
    }
    else if (a == 2)
    {
        LoginScr.imgTitle = GameCanvas.LoadImage("/mainImage/logo1E.png");
        T3.load();
        ServerListScreen.linkweb = "http://dragonball.indonaga.com";
    }
}
}


