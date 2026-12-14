// <copyright file="LocalePT_PT.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Localization/LocalePT_PT.cs
// Numbered translation entries map to LocaleEN.cs via LocaleTranslatedSource.

namespace UniqueBuildings
{
    public sealed class LocalePT_PT : LocaleTranslatedSource
    {
        private static readonly string[] s_Text =
        {
            // Mod title
            "Realistic Signature Buildings (Edifícios emblemáticos realistas)", // 0

            // Tabs
            "Ações", // 1
            "Sobre", // 2

            // Groups
            "Bónus de edifícios emblemáticos", // 3
            "Desbloqueio de edifícios emblemáticos", // 4
            "Colocação", // 5
            "Cidade atual", // 6
            "Informações", // 7
            "Depuração / Registo", // 8

            // Signature Bonuses
            "Bónus para toda a cidade", // 9
            "• <Só a primeira cópia> **(predefinição)** = uma fonte de bónus global por tipo de edifício único ou emblemático.\n• <Sem bónus globais> = desativa os bónus globais gerais destes edifícios. Atratividade separada.\n• <Acumulação normal> = cada cópia colocada conta.\nNota: <o texto verde dos bónus> continua visível mesmo sem o bónus, pois faz parte da descrição.\nConsulta **Estado** para as contagens ou **Sobre > Relatório de estado no registo** para os valores reais dos modificadores da cidade.", // 10
            "Só a primeira cópia", // 11
            "Sem bónus globais", // 12
            "Acumulação normal", // 13

            // Independent city-wide Attractiveness
            "Atratividade global", // 14
            "Uma regra de atratividade global de **todos** os edifícios únicos e emblemáticos, independentemente da zona.\n• <Só a primeira cópia> **(predefinição)** = um bónus de atratividade global por tipo elegível.\n• <Acumulação normal> = cada cópia contribui com o seu bónus de atratividade global.\n• <Sem bónus de atratividade> = ignora a atratividade global destes edifícios elegíveis.\n**A atratividade atrai turistas.** A atratividade própria de cada edifício mantém-se.\nNota: <o texto verde dos bónus> continua visível mesmo sem o bónus, pois faz parte da descrição.", // 15
            "Seguir definição geral", // 16
            "Só a primeira cópia", // 17
            "Acumulação normal", // 18
            "Sem bónus de atratividade", // 19

            // Nearby Signature effects
            "Efeitos nas proximidades", // 20
            "• <Efeitos normais nas proximidades> **(predefinição)** = Cada cópia elegível de edifício único ou emblemático mantém os efeitos nas proximidades.\n• <Só a primeira cópia> = uma por tipo.\n• <Sem efeitos nas proximidades> = desativa os efeitos normais; as penalizações por abandono mantêm-se.\n**A atratividade do edifício** não muda.", // 21
            "Efeitos normais nas proximidades", // 22
            "Só a primeira cópia", // 23
            "Sem efeitos nas proximidades", // 24

            // Signature Unlocks
            "Desbloquear todos os edifícios emblemáticos", // 25
            "**LIGADO** = desbloqueia edifícios emblemáticos sem requisitos de população, zonamento ou outros requisitos de progresso.\n**DESLIGADO** (predefinição) = progressão normal do jogo.\n**Importante:** desbloqueia apenas <edifícios emblemáticos>.\nOutros serviços únicos, como o Quartel-General da Polícia ou o Gabinete Central de Informações, continuam a exigir <pontos de desenvolvimento> na árvore de progressão do jogo.", // 26
            "Ocultar pop-ups de desbloqueio em massa do RSB", // 27
            "**LIGADO** (predefinição) = oculta os pop-ups ao desbloquear todos os edifícios emblemáticos com o RSB.\n- Os pop-ups normais do jogo ainda podem aparecer, por exemplo ao começar num marco mais avançado.\n- A opção global tem prioridade. A tua preferência é mantida.", // 28

            // Multiple Unique
            "Permitir várias cópias", // 29
            "**LIGADO (predefinição)** = permite várias cópias de qualquer edifício marcado pelo jogo como único, incluindo emblemáticos.\n**DESLIGADO** = repõe o limite normal de um por cidade quando possível. <Anarchy> também pode influenciar a colocação.", // 30
            "Mostrar os edifícios claramente ao colocar", // 31
            "**LIGADO (predefinição)** = <vista desimpedida>: evita escurecimento, mapa colorido e painel informativo automáticos ao colocar edifícios únicos ou emblemáticos.\n**DESLIGADO** = comportamento automático normal.\nPodes continuar a abrir o painel de informações manualmente. <Toggle Overlays> tem prioridade.", // 32

            // Status
            "Regra de edifícios únicos", // 33
            "**Várias cópias permitidas** = Limite de um por cidade desativado.\n**Um de cada tipo** = Limite normal ativo.\n<Anarchy> também pode permitir cópias de forma independente.\n**Cópias ilimitadas ainda permitidas** = O limite continua desativado. Outro mod pode influenciar, mas a causa não foi confirmada.\nA regra de colocação não indica quais os bónus globais ativos.", // 34
            "Edifícios emblemáticos", // 35
            "**Colocados** = todos os edifícios emblemáticos.\n**Tipos** = modelos diferentes.\n<Cópias extra> = além do primeiro de cada tipo.\nInclui edifícios sem bónus global.", // 36
            "Bónus globais de edifícios emblemáticos", // 37
            "**Ativos / Total** = fontes emblemáticas contabilizadas pelas regras de grupo / encontradas na cidade.\n<bloqueados> = fontes excluídas pelas regras de grupo, não todos os edifícios extra.\n**Atratividade independente:** uma fonte bloqueada pode contribuir se a regra o permitir.\nEfeitos nas proximidades e atratividade própria são separados.", // 38
            // Other Unique city-wide bonuses
            "Bónus urbanos de outros edifícios únicos", // 39
            "Bónus globais de edifícios únicos não emblemáticos, como a câmara municipal.\n**Ativos / Total** = fontes contabilizadas pela regra de grupo / encontradas.\n<bloqueados> = fontes excluídas pela regra. Serviços comuns não únicos não são contabilizados.", // 40
            // Redundant mods
            "Mods redundantes detetados", // 41
            "**Nenhum** = não foi detetado outro mod conhecido de colocação múltipla de edifícios únicos.\n<Anarchy> é compatível e não aparece aqui.\nRemove outros mods de edifícios únicos ilimitados para evitar funções de colocação sobrepostas.", // 42
            // Localized Status values (not translated in log reports)
            "Nenhuma cidade carregada", // 43
            "A carregar…", // 44
            "Carrega uma cidade para veres o estado", // 45
            "Várias cópias permitidas", // 46
            "Anarchy permite várias cópias", // 47
            "Cópias ilimitadas ainda permitidas", // 48
            "Um de cada tipo", // 49
            "Regras de colocação mistas", // 50
            "{0} construídos | {1} tipos | {2} cópias extra", // 51
            "{0}/{1} ativos | {2} bloqueados", // 52
            "Nenhum", // 53

            // About
            "Mod", // 54
            "Nome apresentado deste mod.", // 55
            "Versão", // 56
            "Versão instalada e tipo de compilação.", // 57
            "Relatório de estado no registo", // 58
            "Regista no log a quantidade atual de edifícios emblemáticos, os bónus da cidade e os efeitos próximos.\nNão altera definições nem efeitos.\nCarrega primeiro uma cidade.", // 59
            "Comparar modos de bónus no log", // 60
            "Para depuração:\nTesta temporariamente todos os modos de bónus da cidade e efeitos próximos enquanto o jogo está em pausa nas Opções.\nDepois volta a aplicar os modos escolhidos.\nOs resultados ficam no log do mod.\nCarrega primeiro uma cidade.", // 61
            "Abrir registo", // 62
            "Abre o registo do mod ou, se indisponível, a pasta dos registos.", // 63

            // ---- New in v0.9.0 ----
            "Estado", // 64
            "Outros edifícios únicos", // 65
            "Residencial global", // 66
            "Bónus globais de edifícios emblemáticos **residenciais**. A zona do edifício determina a regra.\n• <Só a primeira cópia> **(predefinição)** = um bónus global por tipo emblemático.\n• <Sem bónus globais> = nenhum bónus dos emblemáticos residenciais.\n• <Acumulação normal> = cada cópia colocada adiciona o seu bónus.\nNota: <o texto verde dos bónus> continua visível mesmo sem o bónus, pois faz parte da descrição.", // 67
            "Comercial global", // 68
            "Bónus globais de edifícios emblemáticos **comerciais**. A zona do edifício determina a regra.\n• <Só a primeira cópia> **(predefinição)** = um bónus global por tipo emblemático.\n• <Sem bónus globais> = nenhum bónus dos emblemáticos comerciais.\n• <Acumulação normal> = cada cópia colocada adiciona o seu bónus.\nNota: <o texto verde dos bónus> continua visível mesmo sem o bónus, pois faz parte da descrição.", // 69
            "Industrial global", // 70
            "Bónus globais de edifícios emblemáticos **industriais**. Os escritórios têm a sua própria regra abaixo.\n• <Só a primeira cópia> **(predefinição)** = um bónus global por tipo emblemático.\n• <Sem bónus globais> = nenhum bónus dos emblemáticos industriais.\n• <Acumulação normal> = cada cópia colocada adiciona o seu bónus.\nNota: <o texto verde dos bónus> continua visível mesmo sem o bónus, pois faz parte da descrição.", // 71
            "Escritórios global", // 72
            "Bónus globais de edifícios emblemáticos **de escritórios**. A zona do edifício determina a regra.\n• <Só a primeira cópia> **(predefinição)** = um bónus global por tipo emblemático.\n• <Sem bónus globais> = nenhum bónus dos emblemáticos de escritórios.\n• <Acumulação normal> = cada cópia colocada adiciona o seu bónus.\nNota: <o texto verde dos bónus> continua visível mesmo sem o bónus, pois faz parte da descrição.", // 73
            "Outros únicos global", // 74
            "Bónus globais de edifícios únicos que **não** são emblemáticos de zona.\nInclui câmara municipal, bancos municipais e edifícios administrativos únicos.\n• <Só a primeira cópia> **(predefinição)** = um bónus global por tipo.\n• <Sem bónus globais> = nenhum bónus destes edifícios.\n• <Acumulação normal> = cada cópia adiciona o seu bónus. As cópias extra requerem <Permitir várias cópias>.\nOs serviços comuns não únicos nunca são alterados.", // 75
            "Atratividade da cidade", // 76
            "• <Só a primeira cópia> = um bónus de atratividade global por tipo único ou emblemático elegível.\n• <Acumulação normal> = cada cópia contribui.\n• <Sem bónus de atratividade> = contribuições elegíveis desativadas.\n**Mostra a regra selecionada, não um valor de bónus.**\nValores reais: **Sobre > Relatório de estado no registo**. As descrições verdes mantêm-se.", // 77
            "Bónus de distritos de parques", // 78
            "Bónus globais de distritos de parques (novidade da 1.7). Este mod <não os reduz>.\nÉ necessária uma política de distrito que conceda o bónus e edifícios de parque correspondentes no distrito:\n**Graduação do zoo** = zoos (instituto superior/universidade), **Manutenção** = parques de diversões, **Doenças** = reservas naturais, **Tolerância fiscal** = parques urbanos, **Orgulho dos parques** = tipos de parque com níveis elevados.\nValores originais, incluindo os limites do jogo.", // 79
            "Verificação de bónus globais", // 80
            "Resultado da última verificação automática dos bónus globais do jogo em comparação com o mod.\n**PASS** = só as cópias bloqueadas perdem bónus; os bónus dos parques e tudo o resto coincidem com o jogo.\n**CHECK** = diferença detetada; envia o registo.\nVerifica ao carregar a cidade, alterar um bónus e usar **Sobre > Relatório de estado no registo**. Retira a pausa durante alguns segundos.", // 81
            "{0} distritos de parques | ainda sem bónus global", // 82
            "{0} distritos de parques | Orgulho {1} | Tolerância fiscal {2} | Graduação zoo {3}/{4} | Manutenção {5} | Doenças {6}", // 83
            "Não verificado – retira a pausa por alguns segundos", // 84
            "PASS | {0} | {1}", // 85
            "CHECK – ver registo | {0} | {1}", // 86
            "Atratividade e efeitos nas proximidades", // 87
            "Ocultar todos os pop-ups de emblemáticos", // 88
            "Oculta todos os pop-ups de desbloqueio de edifícios emblemáticos (desligado por predefinição):\n- Inclui RSB, o jogo base, DLC e pacotes regionais, como Iceflake Arena e edifícios do pacote do Reino Unido.\n- Funciona mesmo sem o desbloqueio do RSB. Não é preciso ativar a opção de ocultar pop-ups em massa.\n- **Não afeta:** os pop-ups de marcos e de subida de nível dos parques continuam a aparecer se estiverem ativados nas opções do jogo.", // 89

            // Visitor capacity diagnostics
            "Capacidade de visitantes no registo", // 90
            "Para depuração:\nMede os lugares de lazer dos edifícios emblemáticos e as capacidades que o mod poderia alterar.\nSó de leitura, sem alterações. Carrega primeiro uma cidade.", // 91
            "Medir capacidade a cada hora", // 92
            "Para depuração:\nUma linha por hora de jogo: locais, lugares e visitantes presentes, separados por edifícios emblemáticos, comuns e mistos.\nPara medições prolongadas. Só de leitura; desliga ao recarregar o mod.", // 93
        };

        public LocalePT_PT(UniqueBldgSettings setting)
            : base(setting)
        {
        }

        protected override string[] Text => s_Text;
    }
}
