// <copyright file="LocaleZH_HANS.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Localization/LocaleZH_HANS.cs
// All 64 translation entries follow LocaleEN.cs order via LocaleTranslatedSource.

namespace UniqueBuildings
{
    public sealed class LocaleZH_HANS : LocaleTranslatedSource
    {
        private static readonly string[] s_Text =
        {
            // Mod title
            "Realistic Signature Buildings (地标)", // 0

            // Tabs
            "操作", // 1
            "关于", // 2

            // Groups
            "标志性建筑加成", // 3
            "解锁标志性建筑", // 4
            "放置", // 5
            "状态", // 6
            "信息", // 7
            "调试 / 日志", // 8

            // Signature Bonuses
            "独特建筑的全市加成", // 9
            "<仅首栋生效> **（默认）** = 每种独特或标志性建筑只计算一栋的全市加成。\n<无全城加成> = 关闭一般加成；城市吸引力可单独设置。\n<原版叠加> = 每栋建筑都提供加成。\n**建筑面板中的绿色加成文字** 始终显示原版说明，即使实际效果已被屏蔽。\n可到 **操作 > 状态** 或日志报告查看。", // 10
            "仅首栋生效", // 11
            "无全城加成", // 12
            "原版叠加", // 13

            // Independent city-wide Attractiveness
            "全市吸引力", // 14
            "<仅首栋生效> **（默认）** = 每种符合条件的独特或标志性建筑只计算一栋的全市吸引力加成。\n<原版叠加> = 每栋都生效。\n<无吸引力加成> = 关闭这些全市加成。\n<跟随全市设置> = 使用上面的规则。\n**吸引力有助于吸引游客。** 建筑自身的吸引力不变。\n**绿色说明文字** 不会随实际效果变化。", // 15
            "跟随全市设置", // 16
            "仅首栋生效", // 17
            "原版叠加", // 18
            "无吸引力加成", // 19

            // Nearby Signature effects
            "独特建筑的周边效果", // 20
            "<原版周边效果> **（默认）** = 每栋独特或标志性建筑都保留周边效果。\n<仅首栋生效> = 每种建筑仅一栋提供周边效果。\n<无周边效果> = 关闭正常效果，但保留废弃建筑的负面影响。\n**建筑自身吸引力** 不变。", // 21
            "原版周边效果", // 22
            "仅首栋生效", // 23
            "无周边效果", // 24

            // Signature Unlocks
            "解锁全部标志性建筑", // 25
            "**开启** = 无需满足人口或进度条件，直接解锁标志性建筑。\n**关闭（默认）** = 按原版条件解锁。\n**其他独特建筑**（如警察总部）仍需在 **游戏进度 > 发展** 使用 <发展点数> 解锁。", // 26
            "隐藏批量解锁标志性建筑的弹窗", // 27
            "**开启**（推荐、默认）= 隐藏本模组批量解锁标志性建筑所产生的弹窗。\n**关闭** = 本模组每解锁一栋新建筑就显示弹窗，可能出现数十甚至数百条。\n游戏的正常解锁通知仍会显示，包括游戏更新、DLC、地区建筑包新增的建筑及城市发展进度带来的通知。", // 28

            // Multiple Unique
            "允许放置多个副本", // 29
            "**开启** = 可以重复放置所有标记为独特的对象，包括标志性建筑。\n**关闭** = 每城只能放一个，除非其他模组允许重复放置。", // 30
            "放置建筑时保持清晰视野", // 31
            "**开启（默认）** = <清晰显示建筑>：放置独特或标志性建筑时，不再自动使建筑变黑、显示彩色地图覆盖层或弹出信息视图。\n**关闭** = 恢复原版自动信息视图。\n你仍可随时手动打开信息视图面板；启用 <Toggle Overlays> 时以该模组为准。", // 32

            // Status
            "独特对象的放置规则", // 33
            "**允许重复放置** = 解除每城一栋的限制。\n**每类仅一栋** = 保留原版限制。\n<Anarchy> 也可能允许重复放置。\n此处不代表加成是否叠加。", // 34
            "标志性建筑", // 35
            "**已建造** = 所有特色建筑总数。\n**类型** = 不同建筑种类数。\n<额外副本> = 每种第一栋之外的建筑。\n无全市加成的建筑也计入。", // 36
            "标志性建筑的全市加成", // 37
            "**生效 / 总计** = 一般规则纳入的全市加成来源 / 全部来源。\n<已阻止> = 一般规则排除的来源，不是所有额外建筑。\n**吸引力独立设置：**一般规则阻止的来源仍可能提供吸引力。\n邻近效果单独计算。", // 38

            // Other Unique city-wide bonuses
            "其他独特建筑的全市加成", // 39
            "市政厅等非标志性独特建筑提供的全市加成。\n生效 / 总数 = 当前计入 / 已发现的加成来源。已屏蔽 = 被设置排除的数量。不包含普通公共服务建筑。", // 40

            // Redundant mods
            "检测到功能重复的模组", // 41
            "**无** = 未检测到已知的重复放置模组。\n<Anarchy> 可以兼容，因此不列在这里。\n建议避免同时使用功能重复的模组。", // 42

            // Localized Status values (not translated in log reports)
            "尚未加载城市", // 43
            "加载中…", // 44
            "请先加载城市再查看状态", // 45
            "允许建造多个副本", // 46
            "Anarchy 允许建造多个副本", // 47
            "仍可无限重复建造", // 48
            "每种只能建一个", // 49
            "放置规则不一致", // 50
            "已建 {0} | 类型 {1} | 额外副本 {2}", // 51
            "生效 {0}/{1} | 已阻止 {2}", // 52
            "无", // 53

            // About
            "模组", // 54
            "此模组的显示名称。", // 55
            "版本", // 56
            "已安装的模组版本和构建类型。", // 57
            "将状态报告写入日志", // 58
            "将当前标志性建筑数量、全城加成和附近效果写入日志。不更改任何设置或效果。请先加载城市。", // 59
            "将加成模式对比写入日志", // 60
            "游戏在选项菜单中暂停时，临时测试全部全城加成和附近效果模式，然后重新应用你选定的模式。结果写入模组日志。请先加载城市。", // 61
            "打开日志", // 62
            "打开模组日志文件；若不存在，则打开日志文件夹。", // 63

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

        public LocaleZH_HANS(UniqueBldgSettings setting)
            : base(setting)
        {
        }

        protected override string[] Text => s_Text;
    }
}
