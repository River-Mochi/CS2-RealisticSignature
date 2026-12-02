// <copyright file="LocaleIT.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Localization/LocaleIT.cs
// All 64 translation entries follow LocaleEN.cs order via LocaleTranslatedSource.

namespace UniqueBuildings
{
    public sealed class LocaleIT : LocaleTranslatedSource
    {
        private static readonly string[] s_Text =
        {
            // Mod title
            "Realistic Signature Buildings (Icone)", // 0

            // Tabs
            "Azioni", // 1
            "Informazioni", // 2

            // Groups
            "Bonus degli edifici distintivi", // 3
            "Sblocco degli edifici distintivi", // 4
            "Posizionamento", // 5
            "Stato", // 6
            "Info", // 7
            "Debug / Registro", // 8

            // Signature Bonuses
            "Bonus cittadini degli edifici unici", // 9
            "<Solo la prima copia> **(predefinito)** = un bonus cittadino per tipo di edificio unico.\n<Nessun bonus cittadino> = disattiva i bonus generali; attrattività separata.\n<Accumulo normale> = ogni copia contribuisce.\n**Le righe verdi** restano visibili anche se il bonus è bloccato.\nControlla **Azioni > Stato** o il rapporto nel registro.", // 10
            "Solo la prima copia", // 11
            "Nessun bonus cittadino", // 12
            "Accumulo normale", // 13

            // Independent city-wide Attractiveness
            "Attrattiva cittadina", // 14
            "<Solo prima copia> **(predefinito)** = un bonus cittadino di attrattività per tipo unico idoneo.\n<Accumulo standard> = tutte le copie contribuiscono.\n<Nessun bonus attrattiva> = questi bonus sono disattivati.\n<Segui impostazione cittadina> = applica la regola precedente.\n**L'attrattività richiama turisti.** Quella del singolo edificio resta invariata.\n**Le righe verdi** sono descrizioni statiche.", // 15
            "Segui impostazione cittadina", // 16
            "Solo prima copia", // 17
            "Accumulo standard", // 18
            "Nessun bonus attrattiva", // 19

            // Nearby Signature effects
            "Effetti nelle vicinanze degli edifici unici", // 20
            "<Effetti vicini normali> **(predefinito)** = ogni copia unica conserva gli effetti locali.\n<Solo la prima copia> = una copia per tipo.\n<Nessun effetto vicino> = disattiva gli effetti normali, non le penalità da abbandono.\n**L'attrattività dell'edificio** non cambia.", // 21
            "Effetti vicini normali", // 22
            "Solo la prima copia", // 23
            "Nessun effetto vicino", // 24

            // Signature Unlocks
            "Sblocca tutti gli edifici distintivi", // 25
            "**ATTIVO** = sblocca gli edifici distintivi senza requisiti di progresso.\n**DISATTIVO (predefinito)** = sblocco normale.\n**Gli altri edifici unici**, come il quartier generale della polizia, richiedono ancora <punti sviluppo> in **Progressione > Sviluppo**.", // 26
            "Nascondi notifiche di sblocco in massa degli edifici distintivi", // 27
            "**ATTIVO** (consigliato, predefinito) = nasconde le notifiche dello sblocco in massa effettuato da questo mod.\n**DISATTIVO** = mostra una notifica per ogni edificio distintivo appena sbloccato dal mod; possono essercene decine o centinaia.\nRestano visibili le normali notifiche del gioco, comprese quelle per nuovi edifici da aggiornamenti, DLC, pacchetti regionali e progressione della città.", // 28

            // Multiple Unique
            "Consenti più copie", // 29
            "**ATTIVO** = consente di costruire più copie degli oggetti unici, inclusi gli edifici distintivi.\n**DISATTIVO** = una copia per città, salvo che un altro mod lo consenta.", // 30
            "Mostra chiaramente gli edifici durante il posizionamento", // 31
            "**ATTIVO (predefinito)** = <visuale libera>: niente oscuramento automatico, sovrapposizioni colorate o pannelli informativi automatici quando posizioni edifici unici.\n**DISATTIVO** = comportamento automatico normale.\nPuoi comunque aprire il pannello informativo manualmente. <Toggle Overlays> ha priorità.", // 32

            // Status
            "Regole per gli edifici unici", // 33
            "**Copie multiple consentite** = limite di uno per città disattivato.\n**Uno per tipo** = limite normale.\n<Anarchy> può consentire copie.\nNon indica se i bonus si sommano.", // 34
            "Edifici distintivi", // 35
            "**Collocati** = tutti gli edifici distintivi.\n**Tipi** = modelli diversi.\n<Copie extra> = oltre il primo per tipo.\nConta anche edifici senza bonus cittadino.", // 36
            "Bonus cittadini degli edifici Signature", // 37
            "**Attivi / Totale** = fornitori ammessi dalla regola generale / tutti quelli presenti.\n<Bloccati> = esclusi da quella regola, non tutte le copie extra.\n**Attrattiva indipendente:** i fornitori bloccati possono comunque dare attrattiva.\nEffetti locali separati.", // 38

            // Other Unique city-wide bonuses
            "Bonus cittadini degli altri edifici unici", // 39
            "Bonus degli edifici unici non Signature, come il Municipio.\nAttivi / Totale = fonti conteggiate / presenti. Bloccati = fonti escluse dalla regola. I servizi normali non sono inclusi.", // 40

            // Redundant mods
            "Mod ridondanti rilevati", // 41
            "**Nessuno** = nessun altro mod noto per piazzare più edifici unici rilevato.\n<Anarchy> è compatibile e non compare qui.\nEvita altri mod con la stessa funzione.", // 42

            // Localized Status values (not translated in log reports)
            "Nessuna città caricata", // 43
            "Caricamento…", // 44
            "Carica una città per vedere lo stato", // 45
            "Copie multiple consentite", // 46
            "Copie multiple consentite da Anarchy", // 47
            "Copie illimitate ancora consentite", // 48
            "Uno per tipo", // 49
            "Regole di posizionamento miste", // 50
            "{0} posizionati | {1} tipi | {2} copie extra", // 51
            "{0}/{1} attivi | {2} bloccati", // 52
            "Nessuno", // 53

            // About
            "Mod", // 54
            "Nome visualizzato del mod.", // 55
            "Versione", // 56
            "Versione installata e tipo di compilazione.", // 57
            "Rapporto di stato nel registro", // 58
            "Scrive nel registro il numero attuale di edifici distintivi, i bonus cittadini e gli effetti nelle vicinanze. Non modifica impostazioni o effetti. Prima carica una città.", // 59
            "Confronta le modalità bonus nel registro", // 60
            "Prova temporaneamente tutte le modalità dei bonus cittadini e degli effetti vicini mentre il gioco è in pausa nelle Opzioni. Poi riapplica le modalità selezionate. Risultati nel registro del mod. Prima carica una città.", // 61
            "Apri registro", // 62
            "Apre il file di registro del mod oppure la cartella dei registri.", // 63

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

        public LocaleIT(UniqueBldgSettings setting)
            : base(setting)
        {
        }

        protected override string[] Text => s_Text;
    }
}
