// <copyright file="LocaleDE.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Localization/LocaleDE.cs
// All 64 translation entries follow LocaleEN.cs order via LocaleTranslatedSource.

namespace UniqueBuildings
{
    public sealed class LocaleDE : LocaleTranslatedSource
    {
        private static readonly string[] s_Text =
        {
            // Mod title
            "Realistic Signature Buildings (Signatur)", // 0

            // Tabs
            "Aktionen", // 1
            "Über", // 2

            // Groups
            "Signaturgebäude-Boni", // 3
            "Signaturgebäude freischalten", // 4
            "Platzierung", // 5
            "Status", // 6
            "Info", // 7
            "Debug / Protokoll", // 8

            // Signature Bonuses
            "Stadtweite Boni einzigartiger Gebäude", // 9
            "<Nur erstes Exemplar> **(Standard)** = ein Stadtbonus pro einzigartigem Gebäudetyp.\n<Keine stadtweiten Boni> = allgemeine Boni einzigartiger Gebäude aus; Attraktivität separat.\n<Vanilla-Stapelung> = jede Kopie zählt.\n**Grüne Bonuszeilen** bleiben im Gebäude-Infobereich sichtbar, auch wenn der Bonus blockiert ist.\nWerte: **Aktionen > Status** oder **Über > Statusbericht ins Protokoll**.", // 10
            "Nur erstes Exemplar", // 11
            "Keine stadtweiten Boni", // 12
            "Vanilla-Stapelung", // 13

            // Independent city-wide Attractiveness
            "Stadtweite Attraktivität", // 14
            "<Nur erste Kopie> **(Standard)** = Stadtattraktivität einmal pro geeignetem einzigartigem Gebäudetyp.\n<Vanilla-Stapelung> = jede Kopie zählt.\n<Kein Attraktivitätsbonus> = diese Stadtboni aus.\n<Stadtweite Einstellung übernehmen> = allgemeine Regel nutzen.\n**Attraktivität lockt Touristen an.** Der eigene Gebäudewert bleibt.\n**Grüne Bonuszeilen** sind feste Beschreibungen.", // 15
            "Stadtweite Einstellung übernehmen", // 16
            "Nur erste Kopie", // 17
            "Vanilla-Stapelung", // 18
            "Kein Attraktivitätsbonus", // 19

            // Nearby Signature effects
            "Nahbereichseffekte einzigartiger Gebäude", // 20
            "<Vanilla-Nahbereichseffekte> **(Standard)** = jede einzigartige Gebäudekopie behält ihre Effekte.\n<Nur erstes Exemplar> = eine Kopie je Gebäudetyp.\n<Keine Nahbereichseffekte> = normale Effekte aus, Strafen verlassener Gebäude bleiben.\n**Gebäudeattraktivität** bleibt unverändert.", // 21
            "Vanilla-Nahbereichseffekte", // 22
            "Nur erstes Exemplar", // 23
            "Keine Nahbereichseffekte", // 24

            // Signature Unlocks
            "Alle Signaturgebäude freischalten", // 25
            "**EIN** = Signaturgebäude ohne Fortschrittsbedingungen freischalten.\n**AUS (Standard)** = normale Freischaltung.\n**Andere einzigartige Dienstgebäude** wie das Polizeipräsidium benötigen weiterhin <Entwicklungspunkte> unter **Fortschritt > Entwicklung**.", // 26
            "Pop-ups beim Massenfreischalten von Signaturgebäuden ausblenden", // 27
            "**EIN** (empfohlen, Standard) = Pop-ups beim massenhaften Freischalten durch diesen Mod ausblenden.\n**AUS** = für jedes durch diesen Mod neu freigeschaltete Signaturgebäude ein Pop-up zeigen. Es können Dutzende oder Hunderte erscheinen.\nNormale Spielmeldungen bleiben sichtbar, auch für neue Gebäude aus Spielupdates, DLC, Region-Paketen oder dem Stadtfortschritt.", // 28

            // Multiple Unique
            "Mehrere Exemplare erlauben", // 29
            "**EIN** = mehrere Exemplare aller als einzigartig markierten Objekte platzieren, einschließlich Signaturgebäuden.\n**AUS** = normalerweise nur ein Exemplar pro Stadt, sofern kein anderer Mod mehrere erlaubt.", // 30
            "Gebäude beim Platzieren klar anzeigen", // 31
            "**EIN (Standard)** = <freie Sicht auf Gebäude>: keine automatische Abdunklung, farbige Kartenansicht oder Infoview beim Platzieren einzigartiger Gebäude.\n**AUS** = normale automatische Infoviews.\nDie Infoansicht lässt sich weiterhin manuell öffnen. <Toggle Overlays> hat Vorrang.", // 32

            // Status
            "Platzierungsregel für einzigartige Objekte", // 33
            "**Mehrere Kopien erlaubt** = Einmal-pro-Stadt-Sperre ist aus.\n**Nur eines je Typ** = normale Sperre aktiv.\n<Anarchy> kann Kopien ebenfalls erlauben.\nDies betrifft Platzierung, nicht Bonus-Stapelung.", // 34
            "Signaturgebäude", // 35
            "**Gebäude** = alle platzierten Signaturgebäude.\n**Typen** = unterschiedliche Signaturtypen.\n<Extra-Kopien> = weitere Exemplare über das erste hinaus.\nAuch Gebäude ohne Stadtbonus zählen.", // 36
            "Stadtweite Boni von Signaturgebäuden", // 37
            "**Aktiv / Gesamt** = Stadtbonus-Quellen gemäß allgemeiner Regel / alle vorhandenen.\n<Blockiert> = durch diese Regel ausgeschlossen, nicht alle Extra-Gebäude.\n**Attraktivität ist unabhängig:** blockierte Quellen können trotzdem Attraktivität geben.\nNahbereich und Gebäudewert sind getrennt.", // 38

            // Other Unique city-wide bonuses
            "Stadtweite Boni der anderen einzigartigen Gebäude", // 39
            "Stadtweite Boni einzigartiger Gebäude außerhalb der Signatur-Kategorie, z. B. Rathaus.\nAktiv / Gesamt = berücksichtigte / vorhandene Bonusquellen. Blockiert = durch die Regel ausgeschlossen. Normale Gebäude zählen nicht.", // 40

            // Redundant mods
            "Überflüssige Mods erkannt", // 41
            "**Keine** = kein bekannter Mod mit derselben Mehrfachplatzierungsfunktion erkannt.\n<Anarchy> ist kompatibel und wird hier nicht angezeigt.\nAndere Mods für unbegrenzte einzigartige Gebäude können sich überschneiden.", // 42

            // Localized Status values (not translated in log reports)
            "Noch keine Stadt geladen", // 43
            "Wird geladen…", // 44
            "Lade zuerst eine Stadt, um den Status zu sehen", // 45
            "Mehrere Exemplare erlaubt", // 46
            "Mehrere Exemplare durch Anarchy erlaubt", // 47
            "Unbegrenzte Exemplare weiterhin möglich", // 48
            "Nur eines pro Typ", // 49
            "Gemischte Platzierungsregeln", // 50
            "{0} platziert | {1} Typen | {2} zusätzliche Exemplare", // 51
            "{0}/{1} aktiv | {2} gesperrt", // 52
            "Keine", // 53

            // About
            "Mod", // 54
            "Anzeigename dieses Mods.", // 55
            "Version", // 56
            "Installierte Modversion und Build-Typ.", // 57
            "Statusbericht ins Log", // 58
            "Schreibt den aktuellen Stand der Signaturgebäude, stadtweiten Boni und Nahbereichseffekte ins Log. Ändert keine Einstellungen oder Effekte. Zuerst eine Stadt laden.", // 59
            "Bonusmodi im Log vergleichen", // 60
            "Testet vorübergehend alle stadtweiten und Nahbereichsmodi, während das Spiel im Optionsmenü pausiert ist. Danach werden deine gewählten Modi erneut angewendet. Ergebnisse stehen im Mod-Log. Zuerst eine Stadt laden.", // 61
            "Protokoll öffnen", // 62
            "Öffnet die Protokolldatei des Mods oder andernfalls den Protokollordner.", // 63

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

        public LocaleDE(UniqueBldgSettings setting)
            : base(setting)
        {
        }

        protected override string[] Text => s_Text;
    }
}
