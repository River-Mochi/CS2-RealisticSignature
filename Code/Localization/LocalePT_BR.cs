// <copyright file="LocalePT_BR.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Localization/LocalePT_BR.cs
// Numbered translation entries map to LocaleEN.cs via LocaleTranslatedSource.

namespace UniqueBuildings
{
    public sealed class LocalePT_BR : LocaleTranslatedSource
    {
        private static readonly string[] s_Text =
        {
            // Mod title
            "Realistic Signature Buildings (Edifícios emblemáticos realistas)", // 0

            // Tabs
            "Ações", // 1
            "Sobre", // 2

            // Groups
            "Bônus de edifícios emblemáticos", // 3
            "Desbloqueio de edifícios emblemáticos", // 4
            "Posicionamento", // 5
            "Cidade atual", // 6
            "Informações", // 7
            "Depuração / Registro", // 8

            // Signature Bonuses
            "Bônus para toda a cidade", // 9
            "• <Só a primeira cópia> **(padrão)** = uma fonte de bônus para a cidade por tipo de edifício único ou emblemático.\n• <Sem bônus para a cidade> = desativa os bônus gerais para a cidade desses edifícios. Atratividade separada.\n• <Acúmulo padrão> = cada cópia colocada conta.\nNota: <o texto verde dos bônus> continua visível mesmo sem o bônus, pois faz parte da descrição.\nConfira **Status** para contagens ou **Sobre > Relatório de status no log** para valores reais dos modificadores da cidade.", // 10
            "Só a primeira cópia", // 11
            "Sem bônus para a cidade", // 12
            "Acúmulo padrão", // 13

            // Independent city-wide Attractiveness
            "Atratividade global", // 14
            "Uma regra para a atratividade global de **todos** os edifícios únicos e emblemáticos, independentemente da zona.\n• <Só a primeira cópia> **(padrão)** = um bônus de atratividade global por tipo elegível.\n• <Acúmulo padrão> = cada cópia contribui com seu bônus de atratividade global.\n• <Sem bônus de atratividade> = ignora a atratividade global desses edifícios elegíveis.\n**A atratividade atrai turistas.** A atratividade própria de cada edifício não muda.\nNota: <o texto verde dos bônus> continua visível mesmo sem o bônus, pois faz parte da descrição.", // 15
            "Seguir configuração geral", // 16
            "Só a primeira cópia", // 17
            "Acúmulo padrão", // 18
            "Sem bônus de atratividade", // 19

            // Nearby Signature effects
            "Efeitos na vizinhança", // 20
            "• <Efeitos próximos padrão> **(padrão)** = Cada cópia elegível de edifício único ou emblemático mantém seus efeitos próximos.\n• <Só a primeira cópia> = uma por tipo.\n• <Sem efeitos próximos> = desativa os efeitos normais; penalidades de edifícios abandonados continuam.\n**A atratividade do edifício** não muda.", // 21
            "Efeitos próximos padrão", // 22
            "Só a primeira cópia", // 23
            "Sem efeitos próximos", // 24

            // Signature Unlocks
            "Desbloquear todos os edifícios emblemáticos", // 25
            "**LIGADO** = libera edifícios emblemáticos sem requisitos de população, zoneamento ou outros requisitos de progresso.\n**DESLIGADO** (padrão) = progressão normal do jogo.\n**Importante:** libera apenas <edifícios emblemáticos>.\nOutros serviços únicos, como a Sede da Polícia ou o Departamento Central de Inteligência, ainda exigem <pontos de desenvolvimento> na árvore de progressão do jogo.", // 26
            "Ocultar pop-ups de desbloqueio em massa do RSB", // 27
            "**LIGADO** (padrão) = oculta os pop-ups ao desbloquear todos os edifícios emblemáticos com o RSB.\n- Os pop-ups normais do jogo ainda podem aparecer, por exemplo ao começar em um marco mais avançado.\n- A opção global tem prioridade. Sua preferência é mantida.", // 28

            // Multiple Unique
            "Permitir várias cópias", // 29
            "**LIGADO (padrão)** = permite várias cópias de qualquer edifício marcado pelo jogo como único, incluindo emblemáticos.\n**DESLIGADO** = restaura o limite normal de um por cidade quando possível. <Anarchy> também pode afetar a colocação.", // 30
            "Mostrar edifícios claramente ao posicionar", // 31
            "**LIGADO (padrão)** = <visual livre>: evita escurecimento, mapa colorido e painel de informações automáticos ao posicionar edifícios únicos ou emblemáticos.\n**DESLIGADO** = comportamento automático original.\nVocê ainda pode abrir o painel de informações manualmente. <Toggle Overlays> tem prioridade.", // 32

            // Status
            "Regra de edifícios únicos", // 33
            "**Várias cópias permitidas** = Limite de um por cidade desativado.\n**Um de cada tipo** = Limite normal ativo.\n<Anarchy> também pode liberar cópias de forma independente.\n**Cópias ilimitadas ainda permitidas** = O limite continua desativado. Outro mod pode influenciar, mas a causa não foi confirmada.\nA regra de construção não indica quais bônus da cidade estão ativos.", // 34
            "Edifícios emblemáticos", // 35
            "**Colocados** = todos os edifícios emblemáticos.\n**Tipos** = modelos diferentes.\n<Cópias extras> = além do primeiro de cada tipo.\nConta edifícios sem bônus global.", // 36
            "Bônus da cidade de edifícios emblemáticos", // 37
            "**Ativos / Total** = fontes emblemáticas contadas pelas regras de grupo / encontradas na cidade.\n<bloqueados> = fontes excluídas pelas regras de grupo, não todos os edifícios extras.\n**Atratividade independente:** uma fonte bloqueada ainda pode contribuir se a regra permitir.\nEfeitos próximos e atratividade própria são separados.", // 38
            // Other Unique city-wide bonuses
            "Bônus urbanos de outros edifícios únicos", // 39
            "Bônus para a cidade de edifícios únicos não emblemáticos, como a prefeitura.\n**Ativos / Total** = fontes contadas pela regra de grupo / encontradas.\n<bloqueados> = fontes excluídas pela regra. Serviços comuns não únicos não entram na contagem.", // 40
            // Redundant mods
            "Mods redundantes detectados", // 41
            "**Nenhum** = nenhum outro mod conhecido de construção ilimitada de edifícios únicos foi detectado.\n<Anarchy> é compatível e não aparece aqui.\nRemova outros mods de edifícios únicos ilimitados para evitar funções de construção sobrepostas.", // 42
            // Localized Status values (not translated in log reports)
            "Nenhuma cidade carregada", // 43
            "Carregando…", // 44
            "Carregue uma cidade para ver o status", // 45
            "Várias cópias permitidas", // 46
            "Anarchy permite várias cópias", // 47
            "Cópias ilimitadas ainda permitidas", // 48
            "Um de cada tipo", // 49
            "Regras de construção mistas", // 50
            "{0} construídos | {1} tipos | {2} cópias extras", // 51
            "{0}/{1} ativos | {2} bloqueados", // 52
            "Nenhum", // 53

            // About
            "Mod", // 54
            "Nome exibido deste mod.", // 55
            "Versão", // 56
            "Versão instalada e tipo de compilação.", // 57
            "Relatório de status no log", // 58
            "Registra no log a quantidade atual de edifícios emblemáticos, os bônus da cidade e os efeitos próximos.\nNão altera configurações nem efeitos.\nCarregue uma cidade primeiro.", // 59
            "Comparar modos de bônus no log", // 60
            "Para depuração:\nTesta temporariamente todos os modos de bônus da cidade e efeitos próximos enquanto o jogo está pausado nas Opções.\nDepois reaplica os modos escolhidos.\nOs resultados ficam no log do mod.\nCarregue uma cidade primeiro.", // 61
            "Abrir registro", // 62
            "Abre o registro do mod ou, se não estiver disponível, a pasta de registros.", // 63

            // ---- New in v0.9.0 ----
            "Status", // 64
            "Outros edifícios únicos", // 65
            "Residencial global", // 66
            "Bônus para a cidade de edifícios emblemáticos **residenciais**. A zona do edifício determina a regra.\n• <Só a primeira cópia> **(padrão)** = um bônus para a cidade por tipo emblemático.\n• <Sem bônus para a cidade> = nenhum bônus dos emblemáticos residenciais.\n• <Acúmulo padrão> = cada cópia colocada soma seu bônus.\nNota: <o texto verde dos bônus> continua visível mesmo sem o bônus, pois faz parte da descrição.", // 67
            "Comercial global", // 68
            "Bônus para a cidade de edifícios emblemáticos **comerciais**. A zona do edifício determina a regra.\n• <Só a primeira cópia> **(padrão)** = um bônus para a cidade por tipo emblemático.\n• <Sem bônus para a cidade> = nenhum bônus dos emblemáticos comerciais.\n• <Acúmulo padrão> = cada cópia colocada soma seu bônus.\nNota: <o texto verde dos bônus> continua visível mesmo sem o bônus, pois faz parte da descrição.", // 69
            "Industrial global", // 70
            "Bônus para a cidade de edifícios emblemáticos **industriais**. Os escritórios têm sua própria regra abaixo.\n• <Só a primeira cópia> **(padrão)** = um bônus para a cidade por tipo emblemático.\n• <Sem bônus para a cidade> = nenhum bônus dos emblemáticos industriais.\n• <Acúmulo padrão> = cada cópia colocada soma seu bônus.\nNota: <o texto verde dos bônus> continua visível mesmo sem o bônus, pois faz parte da descrição.", // 71
            "Escritórios global", // 72
            "Bônus para a cidade de edifícios emblemáticos **de escritórios**. A zona do edifício determina a regra.\n• <Só a primeira cópia> **(padrão)** = um bônus para a cidade por tipo emblemático.\n• <Sem bônus para a cidade> = nenhum bônus dos emblemáticos de escritórios.\n• <Acúmulo padrão> = cada cópia colocada soma seu bônus.\nNota: <o texto verde dos bônus> continua visível mesmo sem o bônus, pois faz parte da descrição.", // 73
            "Outros únicos global", // 74
            "Bônus para a cidade de edifícios únicos que **não** são emblemáticos de zona.\nInclui prefeitura, bancos municipais e edifícios administrativos únicos.\n• <Só a primeira cópia> **(padrão)** = um bônus para a cidade por tipo.\n• <Sem bônus para a cidade> = nenhum bônus desses edifícios.\n• <Acúmulo padrão> = cada cópia soma seu bônus. Cópias extras exigem <Permitir várias cópias>.\nServiços comuns não únicos nunca são alterados.", // 75
            "Atratividade da cidade", // 76
            "• <Só a primeira cópia> = um bônus de atratividade global por tipo único ou emblemático elegível.\n• <Acúmulo padrão> = cada cópia contribui.\n• <Sem bônus de atratividade> = contribuições elegíveis desativadas.\n**Mostra a regra selecionada, não um valor de bônus.**\nValores reais: **Sobre > Relatório de status no log**. As descrições verdes não mudam.", // 77
            "Bônus de distritos de parques", // 78
            "Bônus globais de distritos de parques (novidade da 1.7). Este mod <não os reduz>.\nÉ preciso uma política de distrito que conceda o bônus e edifícios de parque correspondentes no distrito:\n**Formatura do zoológico** = zoológicos (faculdade/universidade), **Manutenção** = parques de diversão, **Doenças** = reservas naturais, **Tolerância fiscal** = parques urbanos, **Orgulho dos parques** = tipos de parque com níveis elevados.\nValores originais, incluindo os limites do jogo.", // 79
            "Verificação de bônus globais", // 80
            "Resultado da última verificação automática dos bônus globais do jogo em relação ao mod.\n**PASS** = só as cópias bloqueadas perdem bônus; os bônus de parques e todo o resto coincidem com o jogo.\n**CHECK** = diferença detectada; envie o log.\nVerifica ao carregar a cidade, alterar um bônus e usar **Sobre > Relatório de status no log**. Tire o jogo da pausa por alguns segundos.", // 81
            "{0} distritos de parques | ainda sem bônus global", // 82
            "{0} distritos de parques | Orgulho {1} | Tolerância fiscal {2} | Formatura zoo {3}/{4} | Manutenção {5} | Doenças {6}", // 83
            "Não verificado – tire a pausa por alguns segundos", // 84
            "PASS | {0} | {1}", // 85
            "CHECK – veja o log | {0} | {1}", // 86
            "Atratividade e efeitos na vizinhança", // 87
            "Ocultar todos os pop-ups de emblemáticos", // 88
            "Oculta todos os pop-ups de desbloqueio de edifícios emblemáticos (desligado por padrão):\n- Inclui RSB, o jogo base, DLCs e pacotes regionais, como Iceflake Arena e edifícios do pacote do Reino Unido.\n- Funciona mesmo sem o desbloqueio do RSB. Não é preciso ativar a opção de ocultar pop-ups em massa.\n- **Não afeta:** pop-ups de marcos e de aumento de nível dos parques continuam aparecendo se estiverem ativados nas opções do jogo.", // 89

            // Visitor capacity diagnostics
            "Capacidade de visitantes no log", // 90
            "Para depuração:\nMede as vagas de lazer dos edifícios emblemáticos e quais capacidades o mod poderia alterar.\nSomente leitura, sem alterações. Carregue uma cidade primeiro.", // 91
            "Medir capacidade a cada hora", // 92
            "Para depuração:\nUma linha por hora do jogo: locais, vagas e visitantes presentes, separados por edifícios emblemáticos, comuns e mistos.\nPara medições longas. Somente leitura; desliga ao recarregar o mod.", // 93
        };

        public LocalePT_BR(UniqueBldgSettings setting)
            : base(setting)
        {
        }

        protected override string[] Text => s_Text;
    }
}
