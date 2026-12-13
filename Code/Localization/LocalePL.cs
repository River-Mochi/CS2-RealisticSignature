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
            "Realistic Signature Buildings (Realistyczne budynki charakterystyczne)", // 0

            // Tabs
            "Działania", // 1
            "O modzie", // 2

            // Groups
            "Premie budynków charakterystycznych", // 3
            "Odblokowywanie budynków charakterystycznych", // 4
            "Umieszczanie", // 5
            "Obecne miasto", // 6
            "Informacje", // 7
            "Debugowanie / Dziennik", // 8

            // Signature Bonuses
            "Bonusy ogólnomiejskie unikatowych budynków", // 9
            "• <Tylko pierwszy egzemplarz> **(domyślnie)** = jedno źródło premii ogólnomiejskiej na typ budynku unikatowego lub charakterystycznego.\n• <Bez premii ogólnomiejskich> = wyłącza ogólne premie tych budynków. Atrakcyjność jest osobna.\n• <Zwykłe sumowanie> = każdy postawiony egzemplarz się liczy.\nUwaga: <zielony tekst premii> w panelu budynku pozostaje widoczny nawet po wyłączeniu premii. To część opisu budynku.\nLiczby: **Stan**. Rzeczywiste modyfikatory miasta: **O modzie > Raport stanu do dziennika**.", // 10
            "Tylko pierwszy egzemplarz", // 11
            "Bez premii ogólnomiejskich", // 12
            "Zwykłe sumowanie", // 13

            // Independent city-wide Attractiveness
            "Atrakcyjność globalna", // 14
            "Jedna reguła atrakcyjności ogólnomiejskiej dla **wszystkich** budynków unikatowych i charakterystycznych, niezależnie od strefy.\n• <Tylko pierwszy egzemplarz> **(domyślnie)** = jedna premia atrakcyjności na kwalifikujący się typ.\n• <Normalne sumowanie> = każdy egzemplarz dodaje premię atrakcyjności.\n• <Bez premii atrakcyjności> = pomija atrakcyjność ogólnomiejską tych budynków.\n**Atrakcyjność przyciąga turystów.** Atrakcyjność samego budynku się nie zmienia.\nUwaga: <zielony tekst premii> w panelu budynku pozostaje widoczny nawet po wyłączeniu premii. To część opisu budynku.", // 15
            "Zgodnie z ustawieniem miasta", // 16
            "Tylko pierwszy egzemplarz", // 17
            "Normalne sumowanie", // 18
            "Bez premii atrakcyjności", // 19

            // Nearby Signature effects
            "Efekty w pobliżu", // 20
            "• <Zwykłe efekty w pobliżu> **(domyślnie)** = Każdy kwalifikujący się egzemplarz budynku unikatowego lub charakterystycznego zachowuje efekty w pobliżu.\n• <Tylko pierwszy egzemplarz> = jedna na typ.\n• <Bez efektów w pobliżu> = wyłącza zwykłe efekty, ale nie kary opuszczonych budynków.\n**Atrakcyjność budynku** nie zmienia się.", // 21
            "Zwykłe efekty w pobliżu", // 22
            "Tylko pierwszy egzemplarz", // 23
            "Bez efektów w pobliżu", // 24

            // Signature Unlocks
            "Odblokuj wszystkie budynki charakterystyczne", // 25
            "**WŁ.** = odblokowuje budynki charakterystyczne bez wymagań populacji, stref i innych warunków postępu.\n**WYŁ.** (domyślnie) = normalny postęp gry.\n**Ważne:** odblokowuje tylko <budynki charakterystyczne>.\nInne unikatowe usługi, np. komenda policji lub centralne biuro wywiadu, nadal wymagają <punktów rozwoju> w drzewie postępu gry.", // 26
            "Ukryj okna masowego odblokowania RSB", // 27
            "**WŁ.** (domyślnie) = ukrywa okna wyświetlane, gdy RSB odblokowuje wszystkie budynki charakterystyczne.\n- Zwykłe powiadomienia gry nadal mogą się pojawiać, np. przy rozpoczęciu od wyższego kamienia milowego.\n- Globalne ukrywanie ma pierwszeństwo. Twój wybór zostaje zapisany.", // 28

            // Multiple Unique
            "Zezwalaj na wiele egzemplarzy", // 29
            "**WŁ. (domyślnie)** = pozwala stawiać wiele egzemplarzy każdego budynku oznaczonego przez grę jako unikatowy, w tym charakterystycznego.\n**WYŁ.** = przywraca w miarę możliwości limit jednego na miasto. <Anarchy> też może wpływać na stawianie.", // 30
            "Wyraźny widok budynków podczas stawiania", // 31
            "**WŁ. (domyślnie)** = <czytelny widok>: bez automatycznego przyciemniania, kolorowej mapy i widoku informacji podczas stawiania budynków unikatowych lub charakterystycznych.\n**WYŁ.** = normalne automatyczne widoki.\nPanel informacji nadal można otworzyć ręcznie. <Toggle Overlays> ma pierwszeństwo.", // 32

            // Status
            "Zasady stawiania obiektów unikatowych", // 33
            "**Można stawiać wiele kopii** = Limit jednego na miasto jest wyłączony.\n**Po jednym z każdego typu** = Obowiązuje normalny limit.\n<Anarchy> może niezależnie pozwalać na dodatkowe egzemplarze.\n**Nadal można stawiać wiele egzemplarzy** = Limit jest nadal wyłączony. Przyczyną może być inny mod, ale nie została potwierdzona.\nZasady stawiania nie określają aktywnych premii ogólnomiejskich.", // 34
            "Budynki charakterystyczne", // 35
            "**Ustawione** = wszystkie budynki charakterystyczne.\n**Typy** = różne rodzaje.\n<Dodatkowe kopie> = kolejne po pierwszej danego typu.\nWlicza budynki bez premii miejskich.", // 36
            "Premie ogólnomiejskie budynków charakterystycznych", // 37
            "**Aktywne / Razem** = źródła premii budynków charakterystycznych liczone według reguł grup / wszystkie znalezione w mieście.\n<Zablokowane> = źródła wykluczone przez reguły grup, nie wszystkie dodatkowe budynki.\n**Atrakcyjność jest niezależna:** zablokowane źródło może ją nadal zwiększać, jeśli pozwala na to jej reguła.\nEfekty lokalne i własna atrakcyjność budynku są osobne.", // 38

            // Other Unique city-wide bonuses
            "Bonusy ogólnomiejskie innych unikatowych budynków", // 39
            "Premie ogólnomiejskie innych budynków unikatowych, np. ratusza.\n**Aktywne / Razem** = źródła liczone według reguły grupy / znalezione.\n<Zablokowane> = wykluczone przez regułę. Zwykłe nieunikatowe usługi nie są liczone.", // 40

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
            "Zapisuje w dzienniku aktualną liczbę budynków charakterystycznych, premie ogólnomiejskie i efekty pobliskie.\nNie zmienia ustawień ani efektów.\nNajpierw wczytaj miasto.", // 59
            "Porównaj tryby premii w dzienniku", // 60
            "Tymczasowo testuje wszystkie tryby premii ogólnomiejskich i efektów pobliskich, gdy gra jest wstrzymana w Opcjach.\nNastępnie ponownie stosuje wybrane tryby.\nWyniki trafiają do dziennika moda.\nNajpierw wczytaj miasto.", // 61
            "Otwórz dziennik", // 62
            "Otwiera dziennik moda, a jeśli jest niedostępny — folder dzienników.", // 63

            // ---- New in v0.9.0 ----
            "Stan", // 64
            "Inne budynki unikatowe", // 65
            "Mieszkalne – globalnie", // 66
            "Premie ogólnomiejskie **mieszkalnych** budynków charakterystycznych. Strefa budynku określa regułę.\n• <Tylko pierwszy egzemplarz> **(domyślnie)** = jedna premia na typ budynku charakterystycznego.\n• <Bez premii ogólnomiejskich> = brak premii z mieszkalnych budynków charakterystycznych.\n• <Zwykłe sumowanie> = każdy egzemplarz dodaje premię.\nUwaga: <zielony tekst premii> w panelu budynku pozostaje widoczny nawet po wyłączeniu premii. To część opisu budynku.", // 67
            "Handlowe – globalnie", // 68
            "Premie ogólnomiejskie **handlowych** budynków charakterystycznych. Strefa budynku określa regułę.\n• <Tylko pierwszy egzemplarz> **(domyślnie)** = jedna premia na typ budynku charakterystycznego.\n• <Bez premii ogólnomiejskich> = brak premii z handlowych budynków charakterystycznych.\n• <Zwykłe sumowanie> = każdy egzemplarz dodaje premię.\nUwaga: <zielony tekst premii> w panelu budynku pozostaje widoczny nawet po wyłączeniu premii. To część opisu budynku.", // 69
            "Przemysłowe – globalnie", // 70
            "Premie ogólnomiejskie **przemysłowych** budynków charakterystycznych. Biurowe mają osobną regułę poniżej.\n• <Tylko pierwszy egzemplarz> **(domyślnie)** = jedna premia na typ budynku charakterystycznego.\n• <Bez premii ogólnomiejskich> = brak premii z przemysłowych budynków charakterystycznych.\n• <Zwykłe sumowanie> = każdy egzemplarz dodaje premię.\nUwaga: <zielony tekst premii> w panelu budynku pozostaje widoczny nawet po wyłączeniu premii. To część opisu budynku.", // 71
            "Biurowe – globalnie", // 72
            "Premie ogólnomiejskie **biurowych** budynków charakterystycznych. Strefa budynku określa regułę.\n• <Tylko pierwszy egzemplarz> **(domyślnie)** = jedna premia na typ budynku charakterystycznego.\n• <Bez premii ogólnomiejskich> = brak premii z biurowych budynków charakterystycznych.\n• <Zwykłe sumowanie> = każdy egzemplarz dodaje premię.\nUwaga: <zielony tekst premii> w panelu budynku pozostaje widoczny nawet po wyłączeniu premii. To część opisu budynku.", // 73
            "Inne unikatowe – globalnie", // 74
            "Premie ogólnomiejskie budynków unikatowych, które **nie** są strefowymi budynkami charakterystycznymi.\nNp. ratusz, banki miejskie i unikatowe budynki administracji.\n• <Tylko pierwszy egzemplarz> **(domyślnie)** = jedna premia na typ budynku.\n• <Bez premii ogólnomiejskich> = brak premii tych budynków.\n• <Zwykłe sumowanie> = każdy egzemplarz dodaje premię. Dodatkowe egzemplarze wymagają <Zezwalaj na wiele egzemplarzy>.\nZwykłe nieunikatowe usługi pozostają bez zmian.", // 75
            "Atrakcyjność miasta", // 76
            "• <Tylko pierwszy egzemplarz> = jedna premia atrakcyjności ogólnomiejskiej na kwalifikujący się typ budynku unikatowego lub charakterystycznego.\n• <Normalne sumowanie> = każdy egzemplarz się liczy.\n• <Bez premii atrakcyjności> = wkład tych budynków wyłączony.\n**Pokazuje wybraną regułę, nie wartość premii.**\nRzeczywiste modyfikatory: **O modzie > Raport stanu do dziennika**. Zielone opisy budynków pozostają bez zmian.", // 77
            "Premie dzielnic parkowych", // 78
            "Premie ogólnomiejskie dzielnic parkowych (nowość w 1.7). Mod <ich nie zmniejsza>.\nPotrzebna jest polityka dzielnicy parkowej dająca premię i odpowiednie obiekty w dzielnicy:\n**Ukończenie studiów w zoo** = zoo (college/uniwersytet), **Utrzymanie** = parki rozrywki, **Choroby** = rezerwaty przyrody, **Tolerancja podatkowa** = parki miejskie, **Duma parkowa** = typy parków z wyższym poziomem.\nOryginalne wartości wraz z limitami gry.", // 79
            "Kontrola premii globalnych", // 80
            "Wynik ostatniej automatycznej kontroli porównującej premie ogólnomiejskie gry i moda.\n**PASS** = tylko zablokowane egzemplarze tracą premie; premie parków i reszta są zgodne z grą.\n**CHECK** = wykryto różnicę; wyślij dziennik.\nKontrola po wczytaniu miasta, zmianie premii i po **O modzie > Raport stanu do dziennika**. Wznów grę na kilka sekund.", // 81
            "{0} dzielnic parkowych | brak premii globalnej", // 82
            "{0} dzielnic parkowych | Duma {1} | Tolerancja podatkowa {2} | Studia zoo {3}/{4} | Utrzymanie {5} | Choroby {6}", // 83
            "Nie sprawdzono – wznów grę na kilka sekund", // 84
            "PASS | {0} | {1}", // 85
            "CHECK – patrz dziennik | {0} | {1}", // 86
            "Atrakcyjność i efekty w pobliżu", // 87
            "Globalnie ukryj okna budynków charakterystycznych", // 88
            "Ukrywa wszystkie okna odblokowania budynków charakterystycznych (domyślnie WYŁ.):\n- Obejmuje RSB, grę podstawową, DLC i pakiety regionalne, np. Iceflake Arena i budynki z pakietu brytyjskiego.\n- Działa także bez odblokowania przez RSB. Nie trzeba włączać ukrywania okien masowego odblokowania.\n- **Bez zmian:** powiadomienia o kamieniach milowych i poziomach parków nadal się pojawiają, jeśli są włączone w opcjach gry.", // 89

            // Visitor capacity report (untranslated)
            "Visitor capacity report to log", // 90
            "For Debugging:\nMeasures how many leisure visitor slots Signature buildings hold, and which of them have a visitor capacity the mod could change.\nReads only; changes no settings, prefabs or capacities.\nLoad a city first.", // 91
        };

        public LocalePL(UniqueBldgSettings setting)
            : base(setting)
        {
        }

        protected override string[] Text => s_Text;
    }
}
