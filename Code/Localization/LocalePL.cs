// <copyright file="LocalePL.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Localization/LocalePL.cs
// All 64 translation entries follow LocaleEN.cs order via LocaleTranslatedSource.

namespace UniqueBuildings
{
    public sealed class LocalePL : LocaleTranslatedSource
    {
        private static readonly string[] s_Text =
        {
            // Mod title
            "Realistic Signature Buildings (Ikony)", // 0

            // Tabs
            "Działania", // 1
            "O modzie", // 2

            // Groups
            "Premie budynków charakterystycznych", // 3
            "Odblokowywanie budynków charakterystycznych", // 4
            "Umieszczanie", // 5
            "Stan", // 6
            "Informacje", // 7
            "Debugowanie / Dziennik", // 8

            // Signature Bonuses
            "Bonusy ogólnomiejskie unikatowych budynków", // 9
            "<Tylko pierwszy egzemplarz> **(domyślnie)** = jeden bonus miejski na typ unikatowego budynku.\n<Bez premii ogólnomiejskich> = wyłącza bonusy ogólne, atrakcyjność jest osobno.\n<Zwykłe sumowanie> = każda kopia się liczy.\n**Zielony tekst premii** pozostaje na panelu nawet po zablokowaniu efektu.\nSprawdź **Akcje > Status** lub raport w dzienniku.", // 10
            "Tylko pierwszy egzemplarz", // 11
            "Bez premii ogólnomiejskich", // 12
            "Zwykłe sumowanie", // 13

            // Independent city-wide Attractiveness
            "Atrakcyjność całego miasta", // 14
            "<Tylko pierwszy egzemplarz> **(domyślnie)** = jedna premia do atrakcyjności miasta na typ objętego regułą budynku unikatowego.\n<Normalne sumowanie> = wszystkie kopie.\n<Bez premii atrakcyjności> = wyłącza te bonusy miejskie.\n<Zgodnie z ustawieniem miasta> = stosuje powyższą regułę.\n**Atrakcyjność przyciąga turystów.** Wartość samego budynku nie zmienia się.\n**Zielone opisy** są stałe.", // 15
            "Zgodnie z ustawieniem miasta", // 16
            "Tylko pierwszy egzemplarz", // 17
            "Normalne sumowanie", // 18
            "Bez premii atrakcyjności", // 19

            // Nearby Signature effects
            "Efekty lokalne unikatowych budynków", // 20
            "<Zwykłe efekty w pobliżu> **(domyślnie)** = każda kopia unikatowego budynku ma efekty w okolicy.\n<Tylko pierwszy egzemplarz> = jedna na typ.\n<Bez efektów w pobliżu> = wyłącza zwykłe efekty, ale nie kary opuszczonych budynków.\n**Atrakcyjność budynku** nie zmienia się.", // 21
            "Zwykłe efekty w pobliżu", // 22
            "Tylko pierwszy egzemplarz", // 23
            "Bez efektów w pobliżu", // 24

            // Signature Unlocks
            "Odblokuj wszystkie budynki charakterystyczne", // 25
            "**WŁ.** = odblokowuje budynki charakterystyczne bez wymagań rozwoju.\n**WYŁ. (domyślnie)** = normalne odblokowywanie.\n**Inne unikatowe budynki**, np. komenda policji, nadal wymagają <punktów rozwoju> w **Postępy > Rozwój**.", // 26
            "Ukryj powiadomienia o zbiorczym odblokowaniu", // 27
            "**WŁ.** (zalecane, domyślnie) = ukrywa powiadomienia o zbiorczym odblokowaniu przez ten mod.\n**WYŁ.** = pokazuje powiadomienie o każdym budynku charakterystycznym nowo odblokowanym przez mod; może ich być kilkadziesiąt lub kilkaset.\nZwykłe powiadomienia gry nadal się pojawiają, także o budynkach z aktualizacji, DLC, pakietów regionalnych i postępów miasta.", // 28

            // Multiple Unique
            "Zezwalaj na wiele egzemplarzy", // 29
            "**WŁ.** = pozwala stawiać wiele egzemplarzy obiektów unikatowych, w tym budynków charakterystycznych.\n**WYŁ.** = jeden egzemplarz na miasto, chyba że inny mod pozwala na więcej.", // 30
            "Wyraźny widok budynków podczas stawiania", // 31
            "**WŁ. (domyślnie)** = <czytelny widok>: bez automatycznego przyciemniania, kolorowej mapy i widoku informacji podczas stawiania unikatowych budynków.\n**WYŁ.** = normalne automatyczne widoki.\nPanel informacji nadal można otworzyć ręcznie. <Toggle Overlays> ma pierwszeństwo.", // 32

            // Status
            "Zasady stawiania obiektów unikatowych", // 33
            "**Wiele kopii dozwolonych** = limit jednego na miasto wyłączony.\n**Jeden z każdego typu** = normalny limit.\n<Anarchy> też może dopuścić kopie.\nNie określa sumowania premii.", // 34
            "Budynki charakterystyczne", // 35
            "**Ustawione** = wszystkie budynki charakterystyczne.\n**Typy** = różne rodzaje.\n<Dodatkowe kopie> = kolejne po pierwszej danego typu.\nWlicza budynki bez premii miejskich.", // 36
            "Bonusy ogólnomiejskie budynków Signature", // 37
            "**Aktywne / Wszystkie** = dostawcy premii według zasady ogólnej / wszyscy w mieście.\n<Zablokowane> = wykluczeni przez tę zasadę, nie wszystkie dodatkowe kopie.\n**Atrakcyjność osobno:** zablokowany dostawca może nadal ją zwiększać.\nEfekty lokalne są osobne.", // 38

            // Other Unique city-wide bonuses
            "Bonusy ogólnomiejskie innych unikatowych budynków", // 39
            "Bonusy unikatowych budynków innych niż Signature, np. ratusza.\nAktywne / Razem = uwzględniane / wszystkie źródła. Zablokowane = wyłączone przez regułę. Zwykłe budynki usługowe nie są liczone.", // 40

            // Redundant mods
            "Wykryte zbędne mody", // 41
            "**Brak** = nie wykryto znanych modów z tą samą funkcją wielokrotnego stawiania.\n<Anarchy> jest zgodny i nie pojawia się tutaj.\nUnikaj innych modów o tej samej funkcji.", // 42

            // Localized Status values (not translated in log reports)
            "Nie wczytano miasta", // 43
            "Wczytywanie…", // 44
            "Najpierw wczytaj miasto, aby zobaczyć stan", // 45
            "Można stawiać wiele kopii", // 46
            "Anarchy pozwala na wiele kopii", // 47
            "Nadal można stawiać wiele egzemplarzy", // 48
            "Po jednym z każdego typu", // 49
            "Mieszane zasady stawiania", // 50
            "Postawiono {0} | typy: {1} | dodatkowe kopie: {2}", // 51
            "Aktywne {0}/{1} | zablokowane {2}", // 52
            "Brak", // 53

            // About
            "Mod", // 54
            "Wyświetlana nazwa moda.", // 55
            "Wersja", // 56
            "Zainstalowana wersja moda i typ kompilacji.", // 57
            "Raport stanu do dziennika", // 58
            "Zapisuje w dzienniku aktualną liczbę budynków charakterystycznych, premie ogólnomiejskie i efekty pobliskie. Nie zmienia ustawień ani efektów. Najpierw wczytaj miasto.", // 59
            "Porównaj tryby premii w dzienniku", // 60
            "Tymczasowo testuje wszystkie tryby premii ogólnomiejskich i efektów pobliskich, gdy gra jest wstrzymana w Opcjach. Następnie ponownie stosuje wybrane tryby. Wyniki trafiają do dziennika moda. Najpierw wczytaj miasto.", // 61
            "Otwórz dziennik", // 62
            "Otwiera dziennik moda, a jeśli jest niedostępny — folder dzienników.", // 63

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

        public LocalePL(UniqueBldgSettings setting)
            : base(setting)
        {
        }

        protected override string[] Text => s_Text;
    }
}
