// <copyright file="LocaleJA.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Localization/LocaleJA.cs
// All 64 translation entries follow LocaleEN.cs order via LocaleTranslatedSource.

namespace UniqueBuildings
{
    public sealed class LocaleJA : LocaleTranslatedSource
    {
        private static readonly string[] s_Text =
        {
            // Mod title
            "Realistic Signature Buildings (名所)", // 0

            // Tabs
            "操作", // 1
            "詳細", // 2

            // Groups
            "シグネチャー建築物のボーナス", // 3
            "シグネチャー建築物の解放", // 4
            "配置", // 5
            "状態", // 6
            "情報", // 7
            "デバッグ / ログ", // 8

            // Signature Bonuses
            "ユニーク施設の都市全体ボーナス", // 9
            "<最初の1棟のみ> **(初期設定)** = ユニーク施設の種類ごとに都市全体ボーナスを1棟分だけ適用。\n<都市全体ボーナスなし> = 一般ボーナスを無効化。魅力度は別設定です。\n<標準の重複適用> = すべての棟が効果を発揮。\n**緑色のボーナス説明** は効果を抑制しても元の内容のまま表示されます。\n結果は **アクション > ステータス** またはログで確認できます。", // 10
            "最初の1棟のみ", // 11
            "都市全体ボーナスなし", // 12
            "標準の重複適用", // 13

            // Independent city-wide Attractiveness
            "都市全体の魅力度", // 14
            "<最初の1棟のみ> **(初期設定)** = 対象となるユニーク施設の種類ごとに魅力度ボーナスを1棟分だけ適用。\n<バニラの重複加算> = すべての棟が適用。\n<魅力度ボーナスなし> = 都市全体への加算を無効化。\n<都市全体の設定に従う> = 上のルールを使用。\n**魅力度は観光客を呼び込みます。** 建物そのものの魅力度は変わりません。\n**緑色の説明文** は固定表示です。", // 15
            "都市全体の設定に従う", // 16
            "最初の1棟のみ", // 17
            "バニラの重複加算", // 18
            "魅力度ボーナスなし", // 19

            // Nearby Signature effects
            "ユニーク施設の周辺効果", // 20
            "<標準の周辺効果> **(初期設定)** = ユニーク施設の全コピーが周辺効果を維持。\n<最初の1棟のみ> = 同じ種類につき1棟だけ有効。\n<周辺効果なし> = 通常の周辺効果を無効化。廃墟の悪影響は維持。\n**建物そのものの魅力度** は変わりません。", // 21
            "標準の周辺効果", // 22
            "最初の1棟のみ", // 23
            "周辺効果なし", // 24

            // Signature Unlocks
            "シグネチャー建築物をすべて解放", // 25
            "**オン** = シグネチャー建築物を人口や進行条件なしで解放。\n**オフ（初期設定）** = 通常どおり解放。\n**警察本部などのユニークな公共施設** は、引き続き **進行 > 開発** で <開発ポイント> が必要です。", // 26
            "シグネチャー建築物の一括解放通知を非表示", // 27
            "**オン**（推奨・初期設定）= このMODによるシグネチャー建築物の一括解放通知を非表示にします。\n**オフ** = このMODが新たに解放した建築物ごとに通知します。数十～数百件表示される場合があります。\nゲームの通常の解放通知は表示されます。アップデート、DLC、地域パックで追加された建築物や都市の進行による通知は対象外です。", // 28

            // Multiple Unique
            "複数の配置を許可", // 29
            "**オン** = シグネチャー建築物を含むユニーク指定の対象を複数配置できます。\n**オフ** = 他のMODが許可しない限り、都市ごとに1つだけです。", // 30
            "配置中の建物を見やすくする", // 31
            "**オン（初期設定）** = <建物を見やすく表示>：ユニーク施設の配置時に自動で暗転・色付きマップ表示・情報ビューが出るのを防ぎます。\n**オフ** = 通常の自動表示に戻します。\n情報ビューパネルは引き続き手動で開けます。<Toggle Overlays> が有効な場合はそちらを優先します。", // 32

            // Status
            "ユニーク建造物の配置ルール", // 33
            "**複数配置可能** = 1都市1棟の制限が解除されています。\n**各種類1棟** = 通常の配置制限。\n<Anarchy> が重複配置を許可する場合もあります。\nボーナスの重複状態とは別です。", // 34
            "シグネチャー建築物", // 35
            "**配置数** = シグネチャー建物の総数。\n**種類** = 異なる建物タイプ。\n<追加コピー> = 各種類の2棟目以降。\n都市全体ボーナスのない建物も含みます。", // 36
            "シグネチャー施設の都市全体ボーナス", // 37
            "**有効 / 合計** = 一般ボーナスの規則で数える提供元 / 全提供元。\n<無効> = 一般規則で除外した提供元で、追加建物すべてではありません。\n**魅力度は独立**しており、一般ボーナスが無効でも魅力度が有効な場合があります。\n周辺効果は別です。", // 38

            // Other Unique city-wide bonuses
            "その他のユニーク施設の都市全体ボーナス", // 39
            "市役所など、シグネチャー以外のユニーク施設が持つ都市全体ボーナスです。\n有効 / 合計 = 適用中 / 存在するボーナス提供元。無効 = 設定により除外された数。通常の公共施設は含みません。", // 40

            // Redundant mods
            "重複するMODを検出", // 41
            "**なし** = 同じ複数配置機能を持つ既知のMODは見つかっていません。\n<Anarchy> は互換性があるため表示されません。\n同じ機能のMODとの併用は避けてください。", // 42

            // Localized Status values (not translated in log reports)
            "都市が読み込まれていません", // 43
            "読み込み中…", // 44
            "状態を見るには先に都市を読み込んでください", // 45
            "複数の設置が可能", // 46
            "Anarchy により複数設置が可能", // 47
            "複数配置が引き続き可能", // 48
            "各種類につき1つ", // 49
            "配置ルールが混在", // 50
            "設置数 {0} | 種類 {1} | 追加分 {2}", // 51
            "有効 {0}/{1} | 無効 {2}", // 52
            "なし", // 53

            // About
            "MOD", // 54
            "このMODの表示名です。", // 55
            "バージョン", // 56
            "インストール済みのMODバージョンとビルドの種類です。", // 57
            "状態レポートをログに出力", // 58
            "現在のシグネチャー建物数、都市全体のボーナス、周辺効果をログに記録します。設定や効果は変更しません。先に都市を読み込んでください。", // 59
            "ボーナスモードを比較してログに記録", // 60
            "オプション画面でゲームが一時停止している間、都市全体のボーナスと周辺効果の各モードを一時的に適用して比較します。その後、選択中のモードを再適用します。結果はMODログに記録します。先に都市を読み込んでください。", // 61
            "ログを開く", // 62
            "MODのログファイルを開きます。ない場合はログフォルダーを開きます。", // 63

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

        public LocaleJA(UniqueBldgSettings setting)
            : base(setting)
        {
        }

        protected override string[] Text => s_Text;
    }
}
