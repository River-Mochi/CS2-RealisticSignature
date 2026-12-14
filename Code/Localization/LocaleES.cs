// <copyright file="LocaleES.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Localization/LocaleES.cs
// Numbered translation entries map to LocaleEN.cs via LocaleTranslatedSource.

namespace UniqueBuildings
{
    public sealed class LocaleES : LocaleTranslatedSource
    {
        private static readonly string[] s_Text =
        {
            // Mod title
            "Realistic Signature Buildings (Edificios emblemáticos realistas)", // 0

            // Tabs
            "Acciones", // 1
            "Acerca de", // 2

            // Groups
            "Bonificaciones de edificios emblemáticos", // 3
            "Desbloqueo de edificios emblemáticos", // 4
            "Colocación", // 5
            "Ciudad actual", // 6
            "Información", // 7
            "Depuración / Registro", // 8

            // Signature Bonuses
            "Bonificaciones de toda la ciudad", // 9
            "• <Solo la primera copia> **(predeterminado)** = una fuente de bonificación global por tipo de edificio único o emblemático.\n• <Sin bonificaciones globales> = desactiva los bonus globales generales de estos edificios. El atractivo es independiente.\n• <Acumulación normal> = cuenta cada copia colocada.\nNota: <el texto verde de bonificación> sigue visible aunque desactives el bonus; es parte de la descripción.\nConsulta **Estado** para los recuentos o **Acerca de > Informe de estado al registro** para los valores reales de los modificadores urbanos.", // 10
            "Solo la primera copia", // 11
            "Sin bonificaciones globales", // 12
            "Acumulación normal", // 13

            // Independent city-wide Attractiveness
            "Atractivo global", // 14
            "Una regla de atractivo global para **todos** los edificios únicos y emblemáticos, sin importar su zona.\n• <Solo la primera copia> **(predeterminado)** = un bonus de atractivo global por tipo compatible.\n• <Acumulación normal> = cada copia aporta su bonus de atractivo global.\n• <Sin bonus de atractivo> = ignora el atractivo global de edificios únicos y emblemáticos compatibles.\n**El atractivo atrae turistas.** El atractivo propio de cada edificio no cambia.\nNota: <el texto verde de bonificación> sigue visible aunque desactives el bonus; es parte de la descripción.", // 15
            "Seguir ajuste global", // 16
            "Solo la primera copia", // 17
            "Acumulación normal", // 18
            "Sin bonus de atractivo", // 19

            // Nearby Signature effects
            "Efectos de proximidad", // 20
            "• <Efectos cercanos normales> **(predeterminado)** = Cada copia compatible de un edificio único o emblemático conserva sus efectos cercanos.\n• <Solo la primera copia> = una copia por tipo.\n• <Sin efectos cercanos> = desactiva los normales; conserva las penalizaciones por abandono.\n**El atractivo del edificio** no cambia.", // 21
            "Efectos cercanos normales", // 22
            "Solo la primera copia", // 23
            "Sin efectos cercanos", // 24

            // Signature Unlocks
            "Desbloquear todos los edificios emblemáticos", // 25
            "**ACTIVADO** = desbloquea edificios emblemáticos sin requisitos de población, zonificación ni otros requisitos de progreso.\n**DESACTIVADO** (predeterminado) = progreso normal.\n**Importante:** solo desbloquea <edificios emblemáticos>.\nOtros servicios únicos, como la Jefatura de Policía o la Oficina Central de Inteligencia, siguen requiriendo <puntos de desarrollo> del árbol de progresión del juego.", // 26
            "Ocultar avisos de desbloqueo masivo de RSB", // 27
            "**SÍ** (por defecto) = oculta los avisos al desbloquear todos los edificios emblemáticos con RSB.\n- Los avisos normales del juego aún pueden aparecer, por ejemplo al empezar con un hito más avanzado.\n- La opción global tiene prioridad. Se conserva tu preferencia.", // 28

            // Multiple Unique
            "Permitir varias copias", // 29
            "**ACTIVADO (predeterminado)** = permite varias copias de cualquier edificio que el juego marque como único, incluidos los emblemáticos.\n**DESACTIVADO** = restablece el límite normal de uno por ciudad cuando sea posible. <Anarchy> también puede afectar a la colocación.", // 30
            "Mostrar los edificios claramente al colocarlos", // 31
            "**ACTIVADO (predeterminado)** = <vista despejada>: evita el oscurecimiento, las capas de color y la vista de información automática al colocar edificios únicos o emblemáticos.\n**DESACTIVADO** = comportamiento automático original.\nPuedes seguir abriendo el panel de información manualmente. <Toggle Overlays> tiene prioridad.", // 32

            // Status
            "Regla de edificios únicos", // 33
            "**Se permiten varias copias** = Se desactiva el límite de uno por ciudad.\n**Uno de cada tipo** = Se aplica el límite normal.\n<Anarchy> también puede permitir copias de forma independiente.\n**Siguen permitidas las copias ilimitadas** = El límite sigue desactivado. Otro mod puede influir, pero no se ha confirmado la causa.\nLa colocación no indica qué bonificaciones globales están activas.", // 34
            "Edificios emblemáticos", // 35
            "**Colocados** = total de edificios emblemáticos.\n**Tipos** = modelos diferentes.\n<Copias extra> = edificios adicionales al primero de cada tipo.\nTambién cuenta edificios sin bonos globales.", // 36
            "Bonificaciones globales de edificios emblemáticos", // 37
            "**Activos / Total** = proveedores globales emblemáticos contados según las reglas de grupo / encontrados en la ciudad.\n<bloqueados> = proveedores excluidos por esas reglas, no todos los edificios extra.\n**El atractivo es independiente:** un proveedor bloqueado aún puede aportarlo si su regla lo permite.\nLos efectos cercanos y el atractivo propio son independientes.", // 38
            // Other Unique city-wide bonuses
            "Bonificaciones urbanas de otros edificios únicos", // 39
            "Bonificaciones globales de edificios únicos no emblemáticos, como el Ayuntamiento.\n**Activos / Total** = proveedores contados por la regla de grupo / encontrados.\n<bloqueados> = excluidos por la regla. No se cuentan servicios normales no únicos.", // 40
            // Redundant mods
            "Mods redundantes detectados", // 41
            "**Ninguno** = no se detectan otros mods conocidos que permitan edificios únicos repetidos.\n<Anarchy> es compatible y no se incluye aquí.\nElimina otros mods de edificios únicos ilimitados para evitar conflictos de colocación.", // 42
            // Localized Status values (not translated in log reports)
            "No hay ninguna ciudad cargada", // 43
            "Cargando…", // 44
            "Carga una ciudad para ver el estado", // 45
            "Se permiten varias copias", // 46
            "Anarchy permite varias copias", // 47
            "Siguen permitidas las copias ilimitadas", // 48
            "Uno de cada tipo", // 49
            "Reglas de colocación mixtas", // 50
            "{0} colocados | {1} tipos | {2} copias extra", // 51
            "{0}/{1} activos | {2} bloqueados", // 52
            "Ninguno", // 53

            // About
            "Mod", // 54
            "Nombre que se muestra para este mod.", // 55
            "Versión", // 56
            "Versión instalada del mod y tipo de compilación.", // 57
            "Informe de estado al registro", // 58
            "Escribe en el registro los recuentos actuales de edificios emblemáticos, las bonificaciones globales y los efectos cercanos.\nNo cambia ajustes ni efectos.\nPrimero carga una ciudad.", // 59
            "Comparar modos de bonificación en el registro", // 60
            "Para depuración:\nPrueba temporalmente todos los modos de bonificación global y efectos cercanos mientras el juego está pausado en Opciones.\nDespués vuelve a aplicar tus modos elegidos.\nLos resultados se guardan en el registro.\nPrimero carga una ciudad.", // 61
            "Abrir registro", // 62
            "Abre el registro del mod o, si no está disponible, la carpeta de registros.", // 63

            // ---- New in v0.9.0 ----
            "Estado", // 64
            "Otros edificios únicos", // 65
            "Residencial global", // 66
            "Bonificaciones globales de edificios emblemáticos **residenciales**. La zona del edificio determina la regla.\n• <Solo la primera copia> **(predeterminado)** = un bonus global por tipo emblemático.\n• <Sin bonificaciones globales> = ninguno de emblemáticos residenciales.\n• <Acumulación normal> = cada copia colocada añade su bonus.\nNota: <el texto verde de bonificación> sigue visible aunque desactives el bonus; es parte de la descripción.", // 67
            "Comercial global", // 68
            "Bonificaciones globales de edificios emblemáticos **comerciales**. La zona del edificio determina la regla.\n• <Solo la primera copia> **(predeterminado)** = un bonus global por tipo emblemático.\n• <Sin bonificaciones globales> = ninguno de emblemáticos comerciales.\n• <Acumulación normal> = cada copia colocada añade su bonus.\nNota: <el texto verde de bonificación> sigue visible aunque desactives el bonus; es parte de la descripción.", // 69
            "Industrial global", // 70
            "Bonificaciones globales de edificios emblemáticos **industriales**. Los de oficinas tienen su propia regla más abajo.\n• <Solo la primera copia> **(predeterminado)** = un bonus global por tipo emblemático.\n• <Sin bonificaciones globales> = ninguno de emblemáticos industriales.\n• <Acumulación normal> = cada copia colocada añade su bonus.\nNota: <el texto verde de bonificación> sigue visible aunque desactives el bonus; es parte de la descripción.", // 71
            "Oficinas global", // 72
            "Bonificaciones globales de edificios emblemáticos **de oficinas**. La zona del edificio determina la regla.\n• <Solo la primera copia> **(predeterminado)** = un bonus global por tipo emblemático.\n• <Sin bonificaciones globales> = ninguno de emblemáticos de oficinas.\n• <Acumulación normal> = cada copia colocada añade su bonus.\nNota: <el texto verde de bonificación> sigue visible aunque desactives el bonus; es parte de la descripción.", // 73
            "Otros únicos global", // 74
            "Bonus globales de edificios únicos que **no** son emblemáticos de zona.\nIncluye ayuntamientos, bancos municipales y edificios administrativos únicos.\n• <Solo la primera copia> **(predeterminado)** = un bonus global por tipo.\n• <Sin bonificaciones globales> = ninguno de estos edificios.\n• <Acumulación normal> = cada copia añade su bonus. Las copias extra requieren <Permitir varias copias>.\nLos servicios normales no únicos nunca se modifican.", // 75
            "Atractivo de la ciudad", // 76
            "• <Solo la primera copia> = un bonus de atractivo global por tipo único o emblemático compatible.\n• <Acumulación normal> = cada copia contribuye.\n• <Sin bonus de atractivo> = desactiva las contribuciones compatibles.\n**Muestra la regla elegida, no el valor del bonus.**\nValores reales: **Acerca de > Informe de estado al registro**. Las descripciones verdes no cambian.", // 77
            "Bonus de distritos de parques", // 78
            "Bonificaciones globales de distritos de parques (novedad de 1.7). Este mod <no las reduce>.\nSe necesita una política de distrito que conceda el bonus y edificios de parque adecuados dentro del distrito:\n**Graduación de zoológico** = zoos (colegio/universidad), **Mantenimiento** = parques de atracciones, **Enfermedad** = reservas naturales, **Tolerancia fiscal** = parques urbanos, **Orgullo de parques** = tipos de parque subidos de nivel.\nValores originales, incluidos los límites del juego.", // 79
            "Comprobación de bonus globales", // 80
            "Última comprobación automática que compara los bonus globales del juego con el resultado del mod.\n**PASS** = solo las copias bloqueadas pierden bonus; los bonus de parques y lo demás coinciden con el juego.\n**CHECK** = hay diferencias; envía el registro.\nSe ejecuta al cargar la ciudad, cambiar una regla de bonus y usar **Acerca de > Informe de estado al registro**. Deja el juego sin pausa unos segundos.", // 81
            "{0} distritos de parques | aún sin bonus global", // 82
            "{0} distritos de parques | Orgullo {1} | Tolerancia fiscal {2} | Graduación zoo {3}/{4} | Mantenimiento {5} | Enfermedad {6}", // 83
            "Sin comprobar – quita la pausa unos segundos", // 84
            "PASS | {0} | {1}", // 85
            "CHECK – ver registro | {0} | {1}", // 86
            "Atractivo y efectos de proximidad", // 87
            "Ocultar todos los avisos de emblemáticos", // 88
            "Oculta todos los avisos de desbloqueo de edificios emblemáticos (desactivado por defecto):\n- Incluye RSB, el juego base, DLC y paquetes regionales, como Iceflake Arena y edificios del paquete del Reino Unido.\n- Funciona incluso sin el desbloqueo de RSB. No hace falta activar la opción de ocultar avisos masivos.\n- **No afecta:** los avisos de hitos y de subida de nivel de parques siguen apareciendo si están activados en las opciones del juego.", // 89

            // Visitor capacity diagnostics
            "Informe de aforo al registro", // 90
            "Para depuración:\nMide las plazas de ocio de edificios emblemáticos y qué aforos podría cambiar el mod.\nSolo lectura; no cambia nada. Carga una ciudad primero.", // 91
            "Medir aforo cada hora", // 92
            "Para depuración:\nUna línea por hora del juego: lugares, plazas y visitantes presentes, separados en emblemáticos, normales y de uso mixto.\nPara mediciones largas, no instantáneas. Solo lectura; se desactiva al recargar el mod.", // 93
        };

        public LocaleES(UniqueBldgSettings setting)
            : base(setting)
        {
        }

        protected override string[] Text => s_Text;
    }
}
