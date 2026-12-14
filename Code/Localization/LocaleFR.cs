// <copyright file="LocaleFR.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Localization/LocaleFR.cs
// Numbered translation entries map to LocaleEN.cs via LocaleTranslatedSource.

namespace UniqueBuildings
{
    public sealed class LocaleFR : LocaleTranslatedSource
    {
        private static readonly string[] s_Text =
        {
            // Mod title
            "Realistic Signature Buildings (Bâtiments emblématiques réalistes)", // 0

            // Tabs
            "Actions", // 1
            "À propos", // 2

            // Groups
            "Bonus des bâtiments emblématiques", // 3
            "Déblocage des bâtiments emblématiques", // 4
            "Placement", // 5
            "Ville actuelle", // 6
            "Infos", // 7
            "Débogage / Journal", // 8

            // Signature Bonuses
            "Bonus à l'échelle de la ville", // 9
            "• <Première copie uniquement> **(par défaut)** = une source de bonus global par type unique ou emblématique.\n• <Aucun bonus global> = désactive les bonus globaux généraux de ces bâtiments. Attractivité séparée.\n• <Cumul normal du jeu> = chaque exemplaire placé compte.\nNote : <le texte vert des bonus> reste visible même si le bonus est désactivé, car il fait partie de la description.\nVoir **Statut** pour les nombres ou **À propos > Rapport d'état dans le journal** pour les valeurs réelles des modificateurs de la ville.", // 10
            "Première copie uniquement", // 11
            "Aucun bonus global", // 12
            "Cumul normal du jeu", // 13

            // Independent city-wide Attractiveness
            "Attractivité globale", // 14
            "Une règle d'attractivité globale pour **tous** les bâtiments uniques et emblématiques, quelle que soit leur zone.\n• <Première copie uniquement> **(par défaut)** = un bonus d'attractivité globale par type éligible.\n• <Cumul normal du jeu> = chaque exemplaire ajoute son bonus.\n• <Aucun bonus d'attrait> = ignore l'attractivité globale de ces bâtiments éligibles.\n**L'attractivité attire les touristes.** L'attractivité propre de chaque bâtiment reste inchangée.\nNote : <le texte vert des bonus> reste visible même si le bonus est désactivé, car il fait partie de la description.", // 15
            "Suivre le réglage global", // 16
            "Première copie uniquement", // 17
            "Cumul normal du jeu", // 18
            "Aucun bonus d'attrait", // 19

            // Nearby Signature effects
            "Effets de proximité", // 20
            "• <Effets de proximité normaux> **(par défaut)** = Chaque exemplaire unique ou emblématique éligible conserve ses effets de proximité.\n• <Première copie uniquement> = un exemplaire par type.\n• <Aucun effet de proximité> = désactive les effets normaux, mais conserve les pénalités d'abandon.\n**L'attractivité propre** du bâtiment ne change pas.", // 21
            "Effets de proximité normaux", // 22
            "Première copie uniquement", // 23
            "Aucun effet de proximité", // 24

            // Signature Unlocks
            "Débloquer tous les bâtiments emblématiques", // 25
            "**ACTIVÉ** = débloque les bâtiments emblématiques sans conditions de population, de zonage ou de progression.\n**DÉSACTIVÉ** (par défaut) = progression normale.\n**Important :** seuls les <bâtiments emblématiques> sont débloqués.\nLes autres services uniques, comme le quartier général de la police ou le bureau central du renseignement, nécessitent toujours des <points de développement> dans l'arbre de progression du jeu.", // 26
            "Masquer les pop-ups de déblocage RSB", // 27
            "**ACTIVÉ** (par défaut) = masque les pop-ups de déblocage de tous les bâtiments emblématiques par RSB.\n- Les pop-ups normaux du jeu peuvent encore apparaître, par exemple en commençant à un jalon plus avancé.\n- Le masquage global est prioritaire. Votre choix reste mémorisé.", // 28

            // Multiple Unique
            "Autoriser plusieurs copies", // 29
            "**ACTIVÉ (par défaut)** = permet plusieurs exemplaires de tout bâtiment que le jeu désigne comme unique, y compris les emblématiques.\n**DÉSACTIVÉ** = rétablit si possible la limite normale d'un exemplaire par ville. <Anarchy> peut aussi influer sur le placement.", // 30
            "Bien voir les bâtiments pendant le placement", // 31
            "**ACTIVÉ (par défaut)** = <vue dégagée> : empêche le noircissement, les cartes colorées et l'ouverture automatique de l'infovue lors du placement de bâtiments uniques ou emblématiques.\n**DÉSACTIVÉ** = comportement automatique normal.\nTu peux toujours ouvrir le panneau d'information manuellement. <Toggle Overlays> reste prioritaire.", // 32

            // Status
            "Règle des bâtiments uniques", // 33
            "**Copies multiples autorisées** = La limite d'un exemplaire par ville est levée.\n**Un seul de chaque** = La limite normale s'applique.\n<Anarchy> peut autoriser plusieurs exemplaires indépendamment.\n**Copies illimitées toujours possibles** = La limite reste levée. Un autre mod peut intervenir, mais la cause n'est pas confirmée.\nLe placement n'indique pas quels bonus globaux sont actifs.", // 34
            "Bâtiments emblématiques", // 35
            "**Placés** = nombre total de bâtiments emblématiques.\n**Types** = modèles différents.\n<Copies supplémentaires> = bâtiments au-delà du premier de chaque type.\nInclut ceux sans bonus global.", // 36
            "Bonus globaux des bâtiments emblématiques", // 37
            "**Actifs / Total** = sources de bonus global emblématiques comptées selon les règles de groupe / présentes en ville.\n<bloqués> = sources exclues par ces règles, pas toutes les copies supplémentaires.\n**L'attractivité est indépendante :** une source bloquée peut encore y contribuer si sa règle le permet.\nLes effets de proximité et l'attractivité propre sont distincts.", // 38
            // Other Unique city-wide bonuses
            "Bonus urbains des autres bâtiments uniques", // 39
            "Bonus globaux des bâtiments uniques non emblématiques, comme l'hôtel de ville.\n**Actifs / Total** = sources prises en compte par la règle de groupe / présentes.\n<bloqués> = sources exclues par la règle. Les services ordinaires non uniques ne comptent pas.", // 40
            // Redundant mods
            "Mods redondants détectés", // 41
            "**Aucun** = aucun autre mod connu de placement multiple détecté.\n<Anarchy> est compatible et n'apparaît pas ici.\nRetirez les autres mods de placement illimité de bâtiments uniques pour éviter les chevauchements.", // 42
            // Localized Status values (not translated in log reports)
            "Aucune ville chargée", // 43
            "Chargement…", // 44
            "Chargez d'abord une ville pour voir l'état", // 45
            "Copies multiples autorisées", // 46
            "Copies multiples autorisées par Anarchy", // 47
            "Copies illimitées toujours possibles", // 48
            "Un seul de chaque", // 49
            "Règles de placement mixtes", // 50
            "{0} placés | {1} types | {2} copies supplémentaires", // 51
            "{0}/{1} actifs | {2} bloqués", // 52
            "Aucun", // 53

            // About
            "Mod", // 54
            "Nom affiché de ce mod.", // 55
            "Version", // 56
            "Version installée et type de compilation.", // 57
            "Rapport d'état dans le journal", // 58
            "Inscrit dans le journal le nombre actuel de bâtiments emblématiques, les bonus globaux et les effets de proximité.\nNe change aucun réglage ni effet.\nChargez d'abord une ville.", // 59
            "Comparer les modes de bonus dans le journal", // 60
            "Pour le débogage :\nTeste temporairement tous les modes de bonus globaux et d'effets de proximité pendant que le jeu est en pause dans les Options.\nRéapplique ensuite vos modes choisis.\nRésultats dans le journal du mod.\nChargez d'abord une ville.", // 61
            "Ouvrir le journal", // 62
            "Ouvre le journal du mod ou, à défaut, le dossier des journaux.", // 63

            // ---- New in v0.9.0 ----
            "Statut", // 64
            "Autres bâtiments uniques", // 65
            "Résidentiel global", // 66
            "Bonus globaux des bâtiments emblématiques **résidentiels**. La zone du bâtiment détermine la règle.\n• <Première copie uniquement> **(par défaut)** = un bonus global par type emblématique.\n• <Aucun bonus global> = aucun bonus des bâtiments emblématiques résidentiels.\n• <Cumul normal du jeu> = chaque exemplaire placé ajoute son bonus.\nNote : <le texte vert des bonus> reste visible même si le bonus est désactivé, car il fait partie de la description.", // 67
            "Commercial global", // 68
            "Bonus globaux des bâtiments emblématiques **commerciaux**. La zone du bâtiment détermine la règle.\n• <Première copie uniquement> **(par défaut)** = un bonus global par type emblématique.\n• <Aucun bonus global> = aucun bonus des bâtiments emblématiques commerciaux.\n• <Cumul normal du jeu> = chaque exemplaire placé ajoute son bonus.\nNote : <le texte vert des bonus> reste visible même si le bonus est désactivé, car il fait partie de la description.", // 69
            "Industriel global", // 70
            "Bonus globaux des bâtiments emblématiques **industriels**. Les bureaux ont leur propre règle ci-dessous.\n• <Première copie uniquement> **(par défaut)** = un bonus global par type emblématique.\n• <Aucun bonus global> = aucun bonus des bâtiments emblématiques industriels.\n• <Cumul normal du jeu> = chaque exemplaire placé ajoute son bonus.\nNote : <le texte vert des bonus> reste visible même si le bonus est désactivé, car il fait partie de la description.", // 71
            "Bureaux global", // 72
            "Bonus globaux des bâtiments emblématiques **de bureaux**. La zone du bâtiment détermine la règle.\n• <Première copie uniquement> **(par défaut)** = un bonus global par type emblématique.\n• <Aucun bonus global> = aucun bonus des bâtiments emblématiques de bureaux.\n• <Cumul normal du jeu> = chaque exemplaire placé ajoute son bonus.\nNote : <le texte vert des bonus> reste visible même si le bonus est désactivé, car il fait partie de la description.", // 73
            "Autres uniques global", // 74
            "Bonus globaux des bâtiments uniques qui ne sont **pas** des emblématiques zonés.\nPar exemple hôtel de ville, banques municipales et bâtiments administratifs uniques.\n• <Première copie uniquement> **(par défaut)** = un bonus global par type.\n• <Aucun bonus global> = aucun bonus de ces bâtiments.\n• <Cumul normal du jeu> = chaque exemplaire ajoute son bonus. Les copies supplémentaires nécessitent <Autoriser plusieurs copies>.\nLes services ordinaires non uniques ne sont jamais modifiés.", // 75
            "Attractivité de la ville", // 76
            "• <Première copie uniquement> = un bonus d'attractivité globale par type unique ou emblématique éligible.\n• <Cumul normal du jeu> = chaque exemplaire contribue.\n• <Aucun bonus d'attrait> = contributions éligibles désactivées.\n**Affiche la règle choisie, pas une valeur de bonus.**\nValeurs réelles : **À propos > Rapport d'état dans le journal**. Les descriptions vertes restent inchangées.", // 77
            "Bonus des districts de parc", // 78
            "Bonus globaux des districts de parc (nouveauté 1.7). Ce mod <ne les réduit pas>.\nIl faut une politique de district accordant le bonus et des bâtiments de parc correspondants dans le district :\n**Diplômes du zoo** = zoos (collège/université), **Entretien** = parcs d'attractions, **Maladie** = réserves naturelles, **Tolérance fiscale** = parcs urbains, **Fierté des parcs** = types de parc ayant gagné des niveaux.\nValeurs du jeu, plafonds compris.", // 79
            "Vérification des bonus globaux", // 80
            "Dernière vérification automatique comparant les bonus globaux du jeu et du mod.\n**PASS** = seules les copies bloquées perdent leurs bonus ; les bonus de parc et le reste correspondent au jeu.\n**CHECK** = différence ; envoyez le journal.\nVérification au chargement, après un changement de bonus et après **À propos > Rapport d'état dans le journal**. Laissez tourner le jeu quelques secondes.", // 81
            "{0} districts de parc | aucun bonus global pour l'instant", // 82
            "{0} districts de parc | Fierté {1} | Tolérance fiscale {2} | Diplômes zoo {3}/{4} | Entretien {5} | Maladie {6}", // 83
            "Non vérifié – reprenez le jeu quelques secondes", // 84
            "PASS | {0} | {1}", // 85
            "CHECK – voir journal | {0} | {1}", // 86
            "Attractivité et effets de proximité", // 87
            "Masquer tous les pop-ups emblématiques", // 88
            "Masque tous les pop-ups de déblocage des bâtiments emblématiques (désactivé par défaut) :\n- Inclut RSB, le jeu de base, les DLC et les packs régionaux, par exemple Iceflake Arena et les bâtiments du pack Royaume-Uni.\n- Fonctionne même sans le déblocage de RSB. Inutile d'activer le masquage du déblocage en masse.\n- **Sans effet sur :** les pop-ups de jalons et de niveaux de parc restent visibles s'ils sont activés dans les options du jeu.", // 89

            // Visitor capacity diagnostics
            "Rapport de capacité dans le journal", // 90
            "Pour le débogage :\nMesure les places de loisirs des bâtiments emblématiques et les capacités modifiables par le mod.\nLecture seule, aucun changement. Chargez d'abord une ville.", // 91
            "Mesurer la capacité chaque heure", // 92
            "Pour le débogage :\nUne ligne par heure de jeu : lieux, places et visiteurs présents, séparés en bâtiments emblématiques, ordinaires et mixtes.\nPour un suivi prolongé, pas un instantané. Lecture seule ; s'arrête au rechargement du mod.", // 93
        };

        public LocaleFR(UniqueBldgSettings setting)
            : base(setting)
        {
        }

        protected override string[] Text => s_Text;
    }
}
