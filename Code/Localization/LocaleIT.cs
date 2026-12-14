// <copyright file="LocaleIT.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Localization/LocaleIT.cs
// Numbered translation entries map to LocaleEN.cs via LocaleTranslatedSource.

namespace UniqueBuildings
{
    public sealed class LocaleIT : LocaleTranslatedSource
    {
        private static readonly string[] s_Text =
        {
            // Mod title
            "Realistic Signature Buildings (Edifici distintivi realistici)", // 0

            // Tabs
            "Azioni", // 1
            "Informazioni", // 2

            // Groups
            "Bonus degli edifici distintivi", // 3
            "Sblocco degli edifici distintivi", // 4
            "Posizionamento", // 5
            "Città attuale", // 6
            "Info", // 7
            "Debug / Registro", // 8

            // Signature Bonuses
            "Bonus per tutta la città", // 9
            "• <Solo la prima copia> **(predefinito)** = una fonte di bonus cittadino per tipo unico o distintivo.\n• <Nessun bonus cittadino> = disattiva i bonus cittadini generali di questi edifici. Attrattività separata.\n• <Accumulo normale> = ogni copia piazzata conta.\nNota: <il testo verde dei bonus> resta visibile anche a bonus disattivato: fa parte della descrizione.\nVedi **Stato** per i conteggi o **Informazioni > Rapporto di stato nel registro** per i valori reali dei modificatori cittadini.", // 10
            "Solo la prima copia", // 11
            "Nessun bonus cittadino", // 12
            "Accumulo normale", // 13

            // Independent city-wide Attractiveness
            "Attrattività globale", // 14
            "Una regola di attrattività cittadina per **tutti** gli edifici unici e distintivi, indipendentemente dalla zona.\n• <Solo la prima copia> **(predefinito)** = un bonus di attrattività globale per tipo idoneo.\n• <Accumulo normale> = ogni copia aggiunge il suo bonus.\n• <Nessun bonus attrattiva> = ignora l'attrattività globale degli edifici idonei.\n**L'attrattività richiama turisti.** Quella del singolo edificio resta invariata.\nNota: <il testo verde dei bonus> resta visibile anche a bonus disattivato: fa parte della descrizione.", // 15
            "Segui impostazione cittadina", // 16
            "Solo la prima copia", // 17
            "Accumulo normale", // 18
            "Nessun bonus attrattiva", // 19

            // Nearby Signature effects
            "Effetti nelle vicinanze", // 20
            "• <Effetti vicini normali> **(predefinito)** = Ogni copia idonea di un edificio unico o distintivo conserva gli effetti locali.\n• <Solo la prima copia> = una copia per tipo.\n• <Nessun effetto vicino> = disattiva gli effetti normali, non le penalità da abbandono.\n**L'attrattività dell'edificio** non cambia.", // 21
            "Effetti vicini normali", // 22
            "Solo la prima copia", // 23
            "Nessun effetto vicino", // 24

            // Signature Unlocks
            "Sblocca tutti gli edifici distintivi", // 25
            "**ATTIVO** = sblocca gli edifici distintivi senza requisiti di popolazione, zonizzazione o altri requisiti di progresso.\n**DISATTIVO** (predefinito) = progressione normale.\n**Importante:** sblocca solo gli <edifici distintivi>.\nGli altri servizi unici, come il quartier generale della polizia o l'ufficio centrale di intelligence, richiedono ancora <punti sviluppo> nell'albero della progressione del gioco.", // 26
            "Nascondi popup di sblocco di massa RSB", // 27
            "**ON** (predefinito) = nasconde i popup quando RSB sblocca tutti gli edifici distintivi.\n- I normali popup del gioco possono ancora apparire, ad esempio iniziando da una pietra miliare più avanzata.\n- L'opzione globale ha la precedenza. La tua preferenza resta salvata.", // 28

            // Multiple Unique
            "Consenti più copie", // 29
            "**ATTIVO (predefinito)** = consente più copie di qualsiasi edificio contrassegnato dal gioco come unico, inclusi quelli distintivi.\n**DISATTIVO** = ripristina, se possibile, il limite normale di uno per città. <Anarchy> può influire sul posizionamento.", // 30
            "Mostra chiaramente gli edifici durante il posizionamento", // 31
            "**ATTIVO (predefinito)** = <visuale libera>: niente oscuramento, sovrapposizioni colorate o pannelli informativi automatici quando posizioni edifici unici o distintivi.\n**DISATTIVO** = comportamento automatico normale.\nPuoi comunque aprire il pannello informativo manualmente. <Toggle Overlays> ha priorità.", // 32

            // Status
            "Regola degli edifici unici", // 33
            "**Copie multiple consentite** = Limite di uno per città disattivato.\n**Uno per tipo** = Limite normale attivo.\n<Anarchy> può consentire più copie in modo indipendente.\n**Copie illimitate ancora consentite** = Il limite resta disattivato. Un altro mod potrebbe influire, ma la causa non è confermata.\nIl posizionamento non indica quali bonus cittadini sono attivi.", // 34
            "Edifici distintivi", // 35
            "**Collocati** = tutti gli edifici distintivi.\n**Tipi** = modelli diversi.\n<Copie extra> = oltre il primo per tipo.\nConta anche edifici senza bonus cittadino.", // 36
            "Bonus cittadini degli edifici distintivi", // 37
            "**Attivi / Totale** = fonti di bonus distintivi conteggiate dalle regole di gruppo / trovate in città.\n<bloccati> = fonti escluse dalle regole, non tutti gli edifici extra.\n**Attrattività indipendente:** una fonte bloccata può contribuire se la relativa regola lo consente.\nEffetti locali e attrattività propria sono separati.", // 38
            // Other Unique city-wide bonuses
            "Bonus cittadini degli altri edifici unici", // 39
            "Bonus cittadini di edifici unici non distintivi, come il municipio.\n**Attivi / Totale** = fonti conteggiate dalla regola di gruppo / trovate.\n<bloccati> = fonti escluse dalla regola. I servizi ordinari non unici non contano.", // 40
            // Redundant mods
            "Mod ridondanti rilevati", // 41
            "**Nessuno** = nessun altro mod noto per piazzare più edifici unici rilevato.\n<Anarchy> è compatibile e non compare qui.\nRimuovi gli altri mod per edifici unici illimitati per evitare sovrapposizioni.", // 42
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
            "Scrive nel registro il numero attuale di edifici distintivi, i bonus cittadini e gli effetti nelle vicinanze.\nNon modifica impostazioni o effetti.\nPrima carica una città.", // 59
            "Confronta le modalità bonus nel registro", // 60
            "Per il debug:\nProva temporaneamente tutte le modalità dei bonus cittadini e degli effetti vicini mentre il gioco è in pausa nelle Opzioni.\nPoi riapplica le modalità selezionate.\nRisultati nel registro del mod.\nPrima carica una città.", // 61
            "Apri registro", // 62
            "Apre il file di registro del mod oppure la cartella dei registri.", // 63

            // ---- New in v0.9.0 ----
            "Stato", // 64
            "Altri edifici unici", // 65
            "Residenziale globale", // 66
            "Bonus cittadini degli edifici distintivi **residenziali**. La zona dell'edificio determina la regola.\n• <Solo la prima copia> **(predefinito)** = un bonus cittadino per tipo distintivo.\n• <Nessun bonus cittadino> = nessuno dagli edifici distintivi residenziali.\n• <Accumulo normale> = ogni copia piazzata aggiunge il suo bonus.\nNota: <il testo verde dei bonus> resta visibile anche a bonus disattivato: fa parte della descrizione.", // 67
            "Commerciale globale", // 68
            "Bonus cittadini degli edifici distintivi **commerciali**. La zona dell'edificio determina la regola.\n• <Solo la prima copia> **(predefinito)** = un bonus cittadino per tipo distintivo.\n• <Nessun bonus cittadino> = nessuno dagli edifici distintivi commerciali.\n• <Accumulo normale> = ogni copia piazzata aggiunge il suo bonus.\nNota: <il testo verde dei bonus> resta visibile anche a bonus disattivato: fa parte della descrizione.", // 69
            "Industriale globale", // 70
            "Bonus cittadini degli edifici distintivi **industriali**. Gli uffici distintivi hanno una regola separata qui sotto.\n• <Solo la prima copia> **(predefinito)** = un bonus cittadino per tipo distintivo.\n• <Nessun bonus cittadino> = nessuno dagli edifici distintivi industriali.\n• <Accumulo normale> = ogni copia piazzata aggiunge il suo bonus.\nNota: <il testo verde dei bonus> resta visibile anche a bonus disattivato: fa parte della descrizione.", // 71
            "Uffici globale", // 72
            "Bonus cittadini degli edifici distintivi **per uffici**. La zona dell'edificio determina la regola.\n• <Solo la prima copia> **(predefinito)** = un bonus cittadino per tipo distintivo.\n• <Nessun bonus cittadino> = nessuno dagli edifici distintivi per uffici.\n• <Accumulo normale> = ogni copia piazzata aggiunge il suo bonus.\nNota: <il testo verde dei bonus> resta visibile anche a bonus disattivato: fa parte della descrizione.", // 73
            "Altri unici globale", // 74
            "Bonus cittadini degli edifici unici che **non** sono distintivi di zona.\nAd esempio municipio, banche cittadine ed edifici amministrativi unici.\n• <Solo la prima copia> **(predefinito)** = un bonus cittadino per tipo.\n• <Nessun bonus cittadino> = nessuno da questi edifici.\n• <Accumulo normale> = ogni copia aggiunge il suo bonus. Le copie extra richiedono <Consenti più copie>.\nI servizi ordinari non unici non vengono modificati.", // 75
            "Attrattività cittadina", // 76
            "• <Solo la prima copia> = un bonus di attrattività globale per tipo unico o distintivo idoneo.\n• <Accumulo normale> = ogni copia contribuisce.\n• <Nessun bonus attrattiva> = contributi idonei disattivati.\n**Mostra la regola scelta, non un valore del bonus.**\nValori reali: **Informazioni > Rapporto di stato nel registro**. Le descrizioni verdi non cambiano.", // 77
            "Bonus dei distretti parco", // 78
            "Bonus cittadini dei distretti parco (novità 1.7). Il mod <non li riduce>.\nServono una politica di distretto che concede il bonus e gli edifici parco corrispondenti nel distretto:\n**Diplomi zoo** = zoo (college/università), **Manutenzione** = parchi divertimento, **Malattia** = riserve naturali, **Tolleranza fiscale** = parchi cittadini, **Orgoglio dei parchi** = tipi di parco saliti di livello.\nValori originali, inclusi i limiti del gioco.", // 79
            "Verifica bonus globali", // 80
            "Ultima verifica automatica dei bonus cittadini del gioco rispetto al risultato del mod.\n**PASS** = solo le copie bloccate perdono i bonus; quelli dei parchi e tutto il resto corrispondono al gioco.\n**CHECK** = differenza; invia il registro.\nVerifica al caricamento, dopo una modifica ai bonus e dopo **Informazioni > Rapporto di stato nel registro**. Lascia il gioco senza pausa per qualche secondo.", // 81
            "{0} distretti parco | nessun bonus globale per ora", // 82
            "{0} distretti parco | Orgoglio {1} | Tolleranza fiscale {2} | Diplomi zoo {3}/{4} | Manutenzione {5} | Malattia {6}", // 83
            "Non verificato – togli la pausa per qualche secondo", // 84
            "PASS | {0} | {1}", // 85
            "CHECK – vedi registro | {0} | {1}", // 86
            "Attrattività ed effetti locali", // 87
            "Nascondi tutti i popup distintivi", // 88
            "Nasconde tutti i popup di sblocco degli edifici distintivi (OFF predefinito):\n- Include RSB, gioco base, DLC e pacchetti regionali, ad esempio Iceflake Arena e gli edifici del pacchetto Regno Unito.\n- Funziona anche senza lo sblocco di RSB. Non serve attivare l'opzione per i popup di massa.\n- **Non modifica:** i popup delle pietre miliari e dei livelli dei parchi restano visibili se attivati nelle opzioni del gioco.", // 89

            // Visitor capacity diagnostics
            "Capacità visitatori nel registro", // 90
            "Per il debug:\nMisura i posti per il tempo libero negli edifici distintivi e le capacità modificabili dal mod.\nSola lettura, nessuna modifica. Carica prima una città.", // 91
            "Misura capacità ogni ora", // 92
            "Per il debug:\nUna riga per ora di gioco: luoghi, posti e visitatori presenti, distinti fra edifici distintivi, normali e misti.\nPer misure prolungate, non istantanee. Sola lettura; si disattiva al ricaricamento del mod.", // 93
        };

        public LocaleIT(UniqueBldgSettings setting)
            : base(setting)
        {
        }

        protected override string[] Text => s_Text;
    }
}
