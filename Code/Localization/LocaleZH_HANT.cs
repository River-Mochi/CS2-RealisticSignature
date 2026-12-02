// <copyright file="LocaleZH_HANT.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Localization/LocaleZH_HANT.cs
// All 64 translation entries follow LocaleEN.cs order via LocaleTranslatedSource.

namespace UniqueBuildings
{
    public sealed class LocaleZH_HANT : LocaleTranslatedSource
    {
        private static readonly string[] s_Text =
        {
            // Mod title
            "Realistic Signature Buildings (地標)", // 0

            // Tabs
            "操作", // 1
            "關於", // 2

            // Groups
            "地標建築加成", // 3
            "解鎖地標建築", // 4
            "放置", // 5
            "狀態", // 6
            "資訊", // 7
            "偵錯 / 紀錄", // 8

            // Signature Bonuses
            "獨特建築的全市加成", // 9
            "<僅第一棟生效> **（預設）** = 每種獨特或標誌性建築只計算一棟的全市加成。\n<無全市加成> = 關閉一般加成；城市吸引力可單獨設定。\n<原版累加> = 每棟建築都提供加成。\n**建築面板中的綠色加成文字** 仍顯示原版說明，即使效果已被停用。\n可至 **操作 > 狀態** 或日誌報告查看。", // 10
            "僅第一棟生效", // 11
            "無全市加成", // 12
            "原版累加", // 13

            // Independent city-wide Attractiveness
            "全市吸引力", // 14
            "<僅首棟生效> **（預設）** = 每種符合條件的獨特或標誌性建築只計算一棟的全市吸引力加成。\n<原版疊加> = 每棟都生效。\n<無吸引力加成> = 關閉這些全市加成。\n<跟隨全市設定> = 使用上面的規則。\n**吸引力有助於吸引遊客。** 建築本身的吸引力不變。\n**綠色說明文字** 不會隨實際效果變更。", // 15
            "跟隨全市設定", // 16
            "僅首棟生效", // 17
            "原版疊加", // 18
            "無吸引力加成", // 19

            // Nearby Signature effects
            "獨特建築的周邊效果", // 20
            "<原版周邊效果> **（預設）** = 每棟獨特或標誌性建築都保留周邊效果。\n<僅第一棟生效> = 每種建築僅一棟提供周邊效果。\n<無周邊效果> = 關閉正常效果，但保留廢棄建築的負面影響。\n**建築本身的吸引力** 不變。", // 21
            "原版周邊效果", // 22
            "僅第一棟生效", // 23
            "無周邊效果", // 24

            // Signature Unlocks
            "解鎖全部標誌性建築", // 25
            "**開啟** = 無須達成人口或進度條件，直接解鎖標誌性建築。\n**關閉（預設）** = 依原版條件解鎖。\n**其他獨特建築**（如警察總部）仍需在 **遊戲進度 > 發展** 使用 <發展點數> 解鎖。", // 26
            "隱藏大量解鎖地標建築時的通知", // 27
            "**開啟**（建議、預設）= 隱藏本模組批量解鎖地標建築所產生的通知。\n**關閉** = 本模組每解鎖一棟新建築就顯示通知，可能出現數十甚至數百則。\n遊戲的正常解鎖通知仍會顯示，包括遊戲更新、DLC、地區建築包新增的建築及城市發展進度帶來的通知。", // 28

            // Multiple Unique
            "允許放置多個複本", // 29
            "**開啟** = 可重複放置標記為獨特的物件，包括地標建築。\n**關閉** = 每座城市只能放一個，除非其他模組允許重複放置。", // 30
            "放置建築時保持清晰視野", // 31
            "**開啟（預設）** = <清楚顯示建築>：放置獨特或標誌性建築時，不再自動讓建築變黑、顯示彩色地圖覆蓋層或彈出資訊視圖。\n**關閉** = 恢復原版自動資訊視圖。\n仍可隨時手動開啟資訊視圖面板；啟用 <Toggle Overlays> 時以該模組為準。", // 32

            // Status
            "獨特物件放置規則", // 33
            "**允許重複放置** = 解除每城一棟的限制。\n**每類僅一棟** = 保留原版限制。\n<Anarchy> 也可能允許重複放置。\n此處不代表加成是否疊加。", // 34
            "地標建築", // 35
            "**已建造** = 所有地標建築總數。\n**類型** = 不同建築種類數。\n<額外副本> = 每種第一棟之外的建築。\n無全市加成的建築也計入。", // 36
            "標誌性建築的全市加成", // 37
            "**生效 / 總計** = 一般規則納入的全市加成來源 / 全部來源。\n<已阻擋> = 一般規則排除的來源，不是所有額外建築。\n**吸引力獨立設定：**一般規則阻擋的來源仍可能提供吸引力。\n鄰近效果另行計算。", // 38

            // Other Unique city-wide bonuses
            "其他獨特建築的全市加成", // 39
            "市政廳等非標誌性獨特建築提供的全市加成。\n生效 / 總數 = 目前計入 / 已發現的加成來源。已停用 = 被設定排除的數量。不包含一般公共服務建築。", // 40

            // Redundant mods
            "偵測到功能重複的模組", // 41
            "**無** = 未偵測到已知的重複放置模組。\n<Anarchy> 可以相容，因此不列在這裡。\n建議避免同時使用功能重複的模組。", // 42

            // Localized Status values (not translated in log reports)
            "尚未載入城市", // 43
            "載入中…", // 44
            "請先載入城市再查看狀態", // 45
            "允許建造多個副本", // 46
            "Anarchy 允許建造多個副本", // 47
            "仍可無限重複建造", // 48
            "每種類型只能建一個", // 49
            "放置規則不一致", // 50
            "已建 {0} | 類型 {1} | 額外副本 {2}", // 51
            "生效 {0}/{1} | 已封鎖 {2}", // 52
            "無", // 53

            // About
            "模組", // 54
            "此模組的顯示名稱。", // 55
            "版本", // 56
            "已安裝的模組版本和建置類型。", // 57
            "將狀態報告寫入記錄", // 58
            "將目前地標建築數量、全市加成和附近效果寫入記錄。不變更任何設定或效果。請先載入城市。", // 59
            "將加成模式比較寫入記錄", // 60
            "遊戲在選項選單中暫停時，暫時測試所有全市加成與附近效果模式，之後重新套用你選定的模式。結果寫入模組記錄。請先載入城市。", // 61
            "開啟紀錄", // 62
            "開啟模組紀錄檔案；若沒有檔案，則開啟紀錄資料夾。", // 63

            // ---- NEW IN v0.9.0: still English, translate these ----
            // Copy the wording from LocaleEN.cs. Keep **bold**, <angle>,
            // \n line breaks and {0}/{1} placeholders exactly as they are.
            "Status", // 64
            "Other Unique Buildings", // 65
            "Residential city-wide", // 66
            "City-wide bonuses from **Residential** Signature buildings. A building's zone decides which rule applies.\n<First copy only> **(default)** = one city-wide bonus per Signature type.\n<No city-wide bonuses> = none from Residential Signatures.\n<Vanilla Stacked Bonuses> = every placed copy adds its bonus.\n**Green bonus text** in building panels stays visible, even when the bonus is blocked.", // 67
            "Commercial city-wide", // 68
            "City-wide bonuses from **Commercial** Signature buildings. A building's zone decides which rule applies.\n<First copy only> **(default)** = one city-wide bonus per Signature type.\n<No city-wide bonuses> = none from Commercial Signatures.\n<Vanilla Stacked Bonuses> = every placed copy adds its bonus.\n**Green bonus text** in building panels stays visible, even when the bonus is blocked.", // 69
            "Industrial city-wide", // 70
            "City-wide bonuses from **Industrial** Signature buildings. Office Signatures have their own rule below.\n<First copy only> **(default)** = one city-wide bonus per Signature type.\n<No city-wide bonuses> = none from Industrial Signatures.\n<Vanilla Stacked Bonuses> = every placed copy adds its bonus.\n**Green bonus text** in building panels stays visible, even when the bonus is blocked.", // 71
            "Office city-wide", // 72
            "City-wide bonuses from **Office** Signature buildings. A building's zone decides which rule applies.\n<First copy only> **(default)** = one city-wide bonus per Signature type.\n<No city-wide bonuses> = none from Office Signatures.\n<Vanilla Stacked Bonuses> = every placed copy adds its bonus.\n**Green bonus text** in building panels stays visible, even when the bonus is blocked.", // 73
            "Other Unique city-wide", // 74
            "City-wide bonuses from Unique buildings that are **not** zoned Signatures.\nIncludes buildings like city hall, city banks, and unique administration buildings.\n<First copy only> **(default)** = one city-wide bonus per building type.\n<No city-wide bonuses> = none from these buildings.\n<Vanilla Stacked Bonuses> = every placed copy adds its bonus. Extra copies need <Allow multiple copies>.\nOrdinary services that are not Unique buildings are never changed.", // 75
            "City-wide Attractiveness", // 76
            "<First copy only> = one city-wide Attractiveness bonus per eligible Unique or Signature type.\n<Vanilla stacking> = every copy contributes.\n<No attractiveness bonus> = eligible Unique and Signature contributions disabled.\n**Shows the selected rule, not a bonus number.**\nFor actual city modifier values, use **About > Status report to log**. Green building descriptions stay unchanged.", // 77
            "Park district city bonus", // 78
            "City-wide bonuses from Park districts (new in 1.7). This mod <does not reduce them>.\nThey need a Park district policy that grants the bonus plus matching park buildings in that district:\n**Zoo graduation** = zoos (college/university), **Maintenance** = amusement buildings, **Sickness** = nature reserves, **Tax tolerance** = city parks, **Park pride** = levelled park types.\nValues are vanilla, including the game's caps.", // 79
            "City-wide bonus check", // 80
            "Result of the last automatic check, comparing the game's own city-wide bonus result with this mod's result.\n**PASS** = only blocked copies lost their bonuses; Park district bonuses and everything else match the game.\n**CHECK** = something differs; send the log.\nThe check runs after loading a city, after changing a bonus setting, and after **About > Status report to log**. It needs the game unpaused for a few seconds.", // 81
            "{0} Park districts | no city-wide park bonus yet", // 82
            "{0} Park districts | Park pride {1} | Tax tolerance {2} | Zoo graduation {3}/{4} | Maintenance {5} | Sickness {6}", // 83
            "Not run yet – unpause the game for a few seconds", // 84
            "PASS | {0} | {1}", // 85
            "CHECK – see log | {0} | {1}", // 86
        };

        public LocaleZH_HANT(UniqueBldgSettings setting)
            : base(setting)
        {
        }

        protected override string[] Text => s_Text;
    }
}
