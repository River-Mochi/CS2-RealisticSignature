// <copyright file="LocaleKO.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Localization/LocaleKO.cs
// All 64 translation entries follow LocaleEN.cs order via LocaleTranslatedSource.

namespace UniqueBuildings
{
    public sealed class LocaleKO : LocaleTranslatedSource
    {
        private static readonly string[] s_Text =
        {
            // Mod title
            "Realistic Signature Buildings (상징건물)", // 0

            // Tabs
            "작업", // 1
            "정보", // 2

            // Groups
            "시그니처 건물 보너스", // 3
            "시그니처 건물 잠금 해제", // 4
            "배치", // 5
            "상태", // 6
            "안내", // 7
            "디버그 / 로그", // 8

            // Signature Bonuses
            "고유 건물의 도시 전체 보너스", // 9
            "<첫 건물만 적용> **(기본값)** = 고유 건물 종류마다 도시 전체 보너스를 한 번만 적용합니다.\n<도시 전체 보너스 없음> = 일반 보너스를 끕니다. 매력도는 별도 설정입니다.\n<기본 중첩> = 모든 복사본이 적용됩니다.\n**초록색 보너스 문구** 는 차단된 경우에도 원래 설명을 표시합니다.\n**동작 > 상태** 또는 로그에서 확인하세요.", // 10
            "첫 건물만 적용", // 11
            "도시 전체 보너스 없음", // 12
            "기본 중첩", // 13

            // Independent city-wide Attractiveness
            "도시 전체 매력도", // 14
            "<첫 번째 건물만> **(기본값)** = 해당 고유 건물 종류마다 도시 전체 매력도 보너스 한 번만 적용.\n<기본 중첩> = 모든 복사본 적용.\n<매력도 보너스 없음> = 해당 도시 전체 보너스 비활성화.\n<도시 전체 설정 따르기> = 위 규칙 사용.\n**매력도는 관광객을 유치합니다.** 건물 자체의 매력도는 그대로입니다.\n**초록색 설명** 은 고정 표시입니다.", // 15
            "도시 전체 설정 따르기", // 16
            "첫 번째 건물만", // 17
            "기본 중첩", // 18
            "매력도 보너스 없음", // 19

            // Nearby Signature effects
            "고유 건물의 주변 효과", // 20
            "<기본 주변 효과> **(기본값)** = 고유 건물의 모든 복사본이 주변 효과를 제공합니다.\n<첫 건물만 적용> = 종류마다 한 채만 적용.\n<주변 효과 없음> = 일반 주변 효과만 끕니다. 방치 건물의 악영향은 유지됩니다.\n**건물 자체 매력도** 는 바뀌지 않습니다.", // 21
            "기본 주변 효과", // 22
            "첫 건물만 적용", // 23
            "주변 효과 없음", // 24

            // Signature Unlocks
            "모든 시그니처 건물 해금", // 25
            "**켜짐** = 진행 조건 없이 모든 시그니처 건물을 해금합니다.\n**꺼짐(기본값)** = 일반 해금 규칙.\n**경찰 본부 등 다른 고유 서비스 건물** 은 여전히 **진행 > 개발**에서 <개발 포인트>가 필요합니다.", // 26
            "시그니처 건물 일괄 잠금 해제 알림 숨기기", // 27
            "**켜짐** (권장, 기본값) = 이 모드의 시그니처 건물 일괄 해제 팝업을 숨깁니다.\n**꺼짐** = 이 모드가 새로 잠금 해제한 건물마다 팝업을 표시합니다. 수십~수백 개가 나타날 수 있습니다.\n게임의 일반 알림은 계속 표시됩니다. 업데이트, DLC, 지역 팩으로 추가된 건물과 도시 진행에 따른 알림은 숨기지 않습니다.", // 28

            // Multiple Unique
            "여러 개 배치 허용", // 29
            "**켜짐** = 시그니처 건물을 포함한 고유 대상의 여러 복제본을 배치할 수 있습니다.\n**꺼짐** = 다른 모드가 허용하지 않으면 도시당 하나만 배치할 수 있습니다.", // 30
            "배치할 때 건물을 선명하게 표시", // 31
            "**켜기(기본값)** = <건물 선명하게 보기>: 고유 건물 배치 시 자동으로 건물이 어두워지거나 색상 지도/정보 보기가 열리는 것을 막습니다.\n**끄기** = 원래 자동 표시 방식.\n정보 보기 패널은 언제든 직접 열 수 있습니다. <Toggle Overlays>가 활성화되면 우선합니다.", // 32

            // Status
            "고유 건물 배치 규칙", // 33
            "**여러 개 배치 가능** = 도시당 하나 제한이 해제됨.\n**종류당 하나** = 기본 제한 적용.\n<Anarchy>도 중복 배치를 허용할 수 있습니다.\n보너스 중첩과는 별개입니다.", // 34
            "시그니처 건물", // 35
            "**배치** = 시그니처 건물 총수.\n**유형** = 서로 다른 건물 종류.\n<추가 복사본> = 각 유형의 첫 건물 외 나머지.\n도시 전체 보너스가 없는 건물도 포함.", // 36
            "시그니처 건물의 도시 전체 보너스", // 37
            "**활성 / 전체** = 일반 규칙에서 적용하는 보너스 제공원 / 전체 제공원.\n<차단> = 일반 규칙으로 제외된 제공원이며 추가 건물 총수와 다릅니다.\n**매력도는 별도:** 일반 보너스가 차단되어도 매력도는 적용될 수 있습니다.\n주변 효과는 별개입니다.", // 38

            // Other Unique city-wide bonuses
            "기타 고유 건물의 도시 전체 보너스", // 39
            "시청처럼 시그니처가 아닌 고유 건물의 도시 전체 보너스입니다.\n활성 / 전체 = 적용 중인 제공자 / 전체 제공자. 차단 = 설정으로 제외된 수입니다. 일반 서비스 건물은 제외됩니다.", // 40

            // Redundant mods
            "중복 모드 감지됨", // 41
            "**없음** = 중복 배치 기능이 겹치는 알려진 모드가 없습니다.\n<Anarchy>는 호환되므로 여기에 표시하지 않습니다.\n같은 기능을 가진 다른 모드와의 중복 사용은 피하세요.", // 42

            // Localized Status values (not translated in log reports)
            "불러온 도시 없음", // 43
            "불러오는 중…", // 44
            "상태를 보려면 먼저 도시를 불러오세요", // 45
            "여러 개 배치 허용", // 46
            "Anarchy가 여러 개 배치를 허용함", // 47
            "여러 개 배치가 계속 허용됨", // 48
            "종류별 하나만", // 49
            "배치 규칙 혼재", // 50
            "배치 {0} | 종류 {1} | 추가 복사본 {2}", // 51
            "활성 {0}/{1} | 차단 {2}", // 52
            "없음", // 53

            // About
            "모드", // 54
            "이 모드의 표시 이름입니다.", // 55
            "버전", // 56
            "설치된 모드 버전과 빌드 종류입니다.", // 57
            "상태 보고서를 로그에 기록", // 58
            "현재 시그니처 건물 수, 도시 전체 보너스, 주변 효과를 로그에 기록합니다. 설정이나 효과는 변경하지 않습니다. 먼저 도시를 불러오세요.", // 59
            "보너스 모드 비교 결과를 로그에 기록", // 60
            "옵션 화면에서 게임이 일시 정지된 동안 도시 전체 보너스와 주변 효과의 모든 모드를 임시로 적용해 비교합니다. 이후 선택한 모드를 다시 적용합니다. 결과는 모드 로그에 기록됩니다. 먼저 도시를 불러오세요.", // 61
            "로그 열기", // 62
            "이 모드의 로그 파일을 엽니다. 없으면 로그 폴더를 엽니다.", // 63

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

        public LocaleKO(UniqueBldgSettings setting)
            : base(setting)
        {
        }

        protected override string[] Text => s_Text;
    }
}
