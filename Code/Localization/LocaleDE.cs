// <copyright file="LocaleDE.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Localization/LocaleDE.cs
// Numbered translation entries map to LocaleEN.cs via LocaleTranslatedSource.

namespace UniqueBuildings
{
    public sealed class LocaleDE : LocaleTranslatedSource
    {
        private static readonly string[] s_Text =
        {
            // Mod title
            "Realistic Signature Buildings (Realistische Signaturgebäude)", // 0

            // Tabs
            "Aktionen", // 1
            "Über", // 2

            // Groups
            "Signaturgebäude-Boni", // 3
            "Signaturgebäude freischalten", // 4
            "Platzierung", // 5
            "Aktuelle Stadt", // 6
            "Info", // 7
            "Debug / Protokoll", // 8

            // Signature Bonuses
            "Stadtweite Boni", // 9
            "• <Nur erstes Exemplar> **(Standard)** = eine stadtweite Bonusquelle je einzigartigem oder Signaturgebäudetyp.\n• <Keine stadtweiten Boni> = allgemeine stadtweite Boni dieser Gebäude deaktivieren. Attraktivität ist separat.\n• <Vanilla-Stapelung> = jedes platzierte Exemplar zählt.\nHinweis: <Grüner Bonustext> bleibt auch bei deaktiviertem Bonus sichtbar; er gehört zur Gebäudebeschreibung.\nSiehe **Status** für Anzahlen oder **Über > Statusbericht ins Log** für tatsächliche Stadtmodifikatoren.", // 10
            "Nur erstes Exemplar", // 11
            "Keine stadtweiten Boni", // 12
            "Vanilla-Stapelung", // 13

            // Independent city-wide Attractiveness
            "Attraktivität stadtweit", // 14
            "Eine Regel für stadtweite Attraktivität aller **einzigartigen und Signaturgebäude**, unabhängig von der Zone.\n• <Nur erstes Exemplar> **(Standard)** = ein Attraktivitätsbonus je geeignetem Typ.\n• <Vanilla-Stapelung> = jedes Exemplar trägt bei.\n• <Kein Attraktivitätsbonus> = stadtweite Attraktivität dieser Gebäude wird ignoriert.\n**Attraktivität lockt Touristen an.** Die eigene Attraktivität jedes Gebäudes bleibt unverändert.\nHinweis: <Grüner Bonustext> bleibt auch bei deaktiviertem Bonus sichtbar; er gehört zur Gebäudebeschreibung.", // 15
            "Stadtweite Einstellung übernehmen", // 16
            "Nur erstes Exemplar", // 17
            "Vanilla-Stapelung", // 18
            "Kein Attraktivitätsbonus", // 19

            // Nearby Signature effects
            "Nahbereichseffekte", // 20
            "• <Vanilla-Nahbereichseffekte> **(Standard)** = Jedes geeignete einzigartige oder Signaturgebäude behält seine Nahbereichseffekte.\n• <Nur erstes Exemplar> = eine Kopie je Gebäudetyp.\n• <Keine Nahbereichseffekte> = normale Effekte aus, Strafen verlassener Gebäude bleiben.\n**Gebäudeattraktivität** bleibt unverändert.", // 21
            "Vanilla-Nahbereichseffekte", // 22
            "Nur erstes Exemplar", // 23
            "Keine Nahbereichseffekte", // 24

            // Signature Unlocks
            "Alle Signaturgebäude freischalten", // 25
            "**EIN** = Signaturgebäude ohne Bevölkerungs-, Zonen- oder andere Fortschrittsanforderungen freischalten.\n**AUS** (Standard) = normaler Spielfortschritt.\n**Wichtig:** Dies entsperrt nur <Signaturgebäude>.\nAndere einzigartige Dienstgebäude wie Polizeipräsidium oder Zentraler Nachrichtendienst benötigen weiterhin <Entwicklungspunkte> im Fortschrittsbaum des Spiels.", // 26
            "RSB-Massenfreischalt-Pop-ups ausblenden", // 27
            "**EIN** (Standard) = Pop-ups durch RSBs Funktion zum Freischalten aller Signaturgebäude ausblenden.\n- Normale Freischaltmeldungen des Spiels können weiterhin erscheinen, z. B. beim Start mit einem höheren Meilenstein.\n- Die globale Option hat Vorrang. Deine Einstellung bleibt gespeichert.", // 28

            // Multiple Unique
            "Mehrere Exemplare erlauben", // 29
            "**EIN (Standard)** = mehrere Exemplare aller vom Spiel als einzigartig markierten Gebäude platzieren, auch Signaturgebäude.\n**AUS** = soweit möglich die normale Einmal-pro-Stadt-Sperre wiederherstellen. <Anarchy> kann die Platzierung ebenfalls beeinflussen.", // 30
            "Gebäude beim Platzieren klar anzeigen", // 31
            "**EIN (Standard)** = <freie Sicht auf Gebäude>: beim Platzieren einzigartiger oder Signaturgebäude keine automatische Abdunklung, farbige Kartenansicht oder Infoview.\n**AUS** = normale automatische Infoviews.\nDie Infoansicht lässt sich weiterhin manuell öffnen. <Toggle Overlays> hat Vorrang.", // 32

            // Status
            "Platzierungsregel einzigartiger Gebäude", // 33
            "**Mehrere Exemplare erlaubt** = Einmal-pro-Stadt-Sperre deaktiviert.\n**Nur eines pro Typ** = Normale Sperre aktiv.\n<Anarchy> kann unabhängig davon mehrere Exemplare erlauben.\n**Unbegrenzte Exemplare weiterhin möglich** = Die Einzigartigkeitsbeschränkung ist weiterhin aus. Ein anderer Mod könnte sie beeinflussen; die Ursache ist nicht bestätigt.\nDie Platzierungsregel sagt nichts über aktive Stadtboni aus.", // 34
            "Signaturgebäude", // 35
            "**Gebäude** = alle platzierten Signaturgebäude.\n**Typen** = unterschiedliche Signaturtypen.\n<Extra-Kopien> = weitere Exemplare über das erste hinaus.\nAuch Gebäude ohne Stadtbonus zählen.", // 36
            "Stadtweite Boni von Signaturgebäuden", // 37
            "**Aktiv / Gesamt** = gemäß Gruppenregeln berücksichtigte Signatur-Bonusquellen / alle in der Stadt gefundenen.\n<gesperrt> = durch Gruppenregeln ausgeschlossen, nicht alle zusätzlichen Gebäude.\n**Attraktivität ist unabhängig:** blockierte Quellen können weiter Attraktivität beitragen, wenn ihre Regel es erlaubt.\nNahbereichseffekte und eigene Gebäudeattraktivität sind separat.", // 38
            // Other Unique city-wide bonuses
            "Stadtweite Boni der anderen einzigartigen Gebäude", // 39
            "Stadtweite Boni anderer einzigartiger Gebäude, z. B. Rathaus.\n**Aktiv / Gesamt** = gemäß Gruppenregel berücksichtigte / gefundene Quellen.\n<gesperrt> = durch die Regel ausgeschlossen. Normale, nicht einzigartige Dienste zählen nicht.", // 40
            // Redundant mods
            "Überflüssige Mods erkannt", // 41
            "**Keine** = kein bekannter Mod mit derselben Mehrfachplatzierungsfunktion erkannt.\n<Anarchy> ist kompatibel und wird hier nicht angezeigt.\nEntferne andere Mods für unbegrenzt viele einzigartige Gebäude, um Überschneidungen zu vermeiden.", // 42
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
            "Schreibt den aktuellen Stand der Signaturgebäude, stadtweiten Boni und Nahbereichseffekte ins Log.\nÄndert keine Einstellungen oder Effekte.\nZuerst eine Stadt laden.", // 59
            "Bonusmodi im Log vergleichen", // 60
            "Zur Fehlersuche:\nTestet vorübergehend alle stadtweiten und Nahbereichsmodi, während das Spiel im Optionsmenü pausiert ist.\nDanach werden deine gewählten Modi erneut angewendet.\nErgebnisse stehen im Mod-Log.\nZuerst eine Stadt laden.", // 61
            "Protokoll öffnen", // 62
            "Öffnet die Protokolldatei des Mods oder andernfalls den Protokollordner.", // 63

            // ---- New in v0.9.0 ----
            "Status", // 64
            "Andere einzigartige Gebäude", // 65
            "Wohnen stadtweit", // 66
            "Stadtweite Boni von **Wohn-Signaturgebäuden**. Die Gebäudezone bestimmt die Regel.\n• <Nur erstes Exemplar> **(Standard)** = ein stadtweiter Bonus je Signaturtyp.\n• <Keine stadtweiten Boni> = keine Boni von Wohn-Signaturgebäuden.\n• <Vanilla-Stapelung> = jedes platzierte Exemplar gibt seinen Bonus.\nHinweis: <Grüner Bonustext> bleibt auch bei deaktiviertem Bonus sichtbar; er gehört zur Gebäudebeschreibung.", // 67
            "Gewerbe stadtweit", // 68
            "Stadtweite Boni von **Gewerbe-Signaturgebäuden**. Die Gebäudezone bestimmt die Regel.\n• <Nur erstes Exemplar> **(Standard)** = ein stadtweiter Bonus je Signaturtyp.\n• <Keine stadtweiten Boni> = keine Boni von Gewerbe-Signaturgebäuden.\n• <Vanilla-Stapelung> = jedes platzierte Exemplar gibt seinen Bonus.\nHinweis: <Grüner Bonustext> bleibt auch bei deaktiviertem Bonus sichtbar; er gehört zur Gebäudebeschreibung.", // 69
            "Industrie stadtweit", // 70
            "Stadtweite Boni von **Industrie-Signaturgebäuden**. Büro-Signaturgebäude haben unten ihre eigene Regel.\n• <Nur erstes Exemplar> **(Standard)** = ein stadtweiter Bonus je Signaturtyp.\n• <Keine stadtweiten Boni> = keine Boni von Industrie-Signaturgebäuden.\n• <Vanilla-Stapelung> = jedes platzierte Exemplar gibt seinen Bonus.\nHinweis: <Grüner Bonustext> bleibt auch bei deaktiviertem Bonus sichtbar; er gehört zur Gebäudebeschreibung.", // 71
            "Büros stadtweit", // 72
            "Stadtweite Boni von **Büro-Signaturgebäuden**. Die Gebäudezone bestimmt die Regel.\n• <Nur erstes Exemplar> **(Standard)** = ein stadtweiter Bonus je Signaturtyp.\n• <Keine stadtweiten Boni> = keine Boni von Büro-Signaturgebäuden.\n• <Vanilla-Stapelung> = jedes platzierte Exemplar gibt seinen Bonus.\nHinweis: <Grüner Bonustext> bleibt auch bei deaktiviertem Bonus sichtbar; er gehört zur Gebäudebeschreibung.", // 73
            "Andere einzigartige stadtweit", // 74
            "Stadtweite Boni einzigartiger Gebäude, die **keine** zonierten Signaturgebäude sind.\nZum Beispiel Rathaus, Stadtbanken und einzigartige Verwaltungsgebäude.\n• <Nur erstes Exemplar> **(Standard)** = ein Stadtbonus je Gebäudetyp.\n• <Keine stadtweiten Boni> = keine Boni dieser Gebäude.\n• <Vanilla-Stapelung> = jedes Exemplar gibt seinen Bonus. Weitere Exemplare benötigen <Mehrere Exemplare erlauben>.\nNormale, nicht einzigartige Dienste bleiben unverändert.", // 75
            "Stadtweite Attraktivität", // 76
            "• <Nur erstes Exemplar> = ein stadtweiter Attraktivitätsbonus je geeignetem einzigartigem oder Signaturtyp.\n• <Vanilla-Stapelung> = jedes Exemplar trägt bei.\n• <Kein Attraktivitätsbonus> = Beiträge geeigneter einzigartiger und Signaturgebäude deaktiviert.\n**Zeigt die gewählte Regel, keinen Bonuswert.**\nTatsächliche Stadtmodifikatoren: **Über > Statusbericht ins Log**. Grüne Gebäudebeschreibungen bleiben unverändert.", // 77
            "Parkbezirksboni", // 78
            "Stadtweite Boni von Parkbezirken (neu in 1.7). Dieser Mod <reduziert sie nicht>.\nErforderlich sind eine passende Parkbezirksrichtlinie und passende Parkgebäude im Bezirk:\n**Zoo-Abschlüsse** = Zoos (College/Universität), **Wartung** = Vergnügungsanlagen, **Krankheit** = Naturreservate, **Steuertoleranz** = Stadtparks, **Parkstolz** = aufgestufte Parktypen.\nOriginalwerte inklusive Spielobergrenzen.", // 79
            "Stadtbonusprüfung", // 80
            "Ergebnis der letzten automatischen Prüfung: Vergleich der stadtweiten Boni des Spiels mit dem Mod-Ergebnis.\n**PASS** = nur blockierte Exemplare verlieren Boni; Parkbezirksboni und alles andere entsprechen dem Spiel.\n**CHECK** = Abweichung; bitte Log senden.\nPrüfung nach dem Laden, nach einer Bonusänderung und nach **Über > Statusbericht ins Log**. Spiel einige Sekunden laufen lassen.", // 81
            "{0} Parkbezirke | noch keine Stadtboni", // 82
            "{0} Parkbezirke | Parkstolz {1} | Steuertoleranz {2} | Zoo-Abschlüsse {3}/{4} | Wartung {5} | Krankheit {6}", // 83
            "Noch nicht geprüft – Spiel kurz laufen lassen", // 84
            "PASS | {0} | {1}", // 85
            "CHECK – siehe Log | {0} | {1}", // 86
            "Attraktivität & Nahbereichseffekte", // 87
            "Signatur-Pop-ups global ausblenden", // 88
            "Alle Pop-ups zum Freischalten von Signaturgebäuden ausblenden (Standard AUS):\n- Gilt für RSB, das Grundspiel, DLCs und Region-Pakete, z. B. Iceflake Arena und Gebäude aus dem UK-Paket.\n- Gilt auch ohne RSBs Freischaltfunktion. Die Massenfreischalt-Option ist nicht nötig.\n- **Unverändert:** Meilenstein- und Parkstufenmeldungen erscheinen weiterhin, sofern in den Spieloptionen aktiviert.", // 89

            // Visitor capacity diagnostics
            "Besucherkapazität ins Log", // 90
            "Zur Fehlersuche:\nErmittelt die Freizeit-Besucherplätze von Signaturgebäuden und welche Kapazitäten der Mod ändern könnte.\nNur lesend, keine Änderungen. Zuerst eine Stadt laden.", // 91
            "Besucherkapazität stündlich erfassen", // 92
            "Zur Fehlersuche:\nPro Spielstunde eine Logzeile: Orte, Plätze und anwesende Besucher, getrennt nach Signatur-, normalen und gemischt genutzten Gebäuden.\nFür längere Messungen statt Momentaufnahmen. Nur lesend; nach Neuladen des Mods aus.", // 93
        };

        public LocaleDE(UniqueBldgSettings setting)
            : base(setting)
        {
        }

        protected override string[] Text => s_Text;
    }
}
