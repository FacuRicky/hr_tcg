# T-005 - Criterios de aceptación del MVP (agente Negocio)

Rama: `docs/T-005-criterios-mvp-negocio`.

## Alcance

Escribo solo en `docs/negocio/` y en este plan.

1. Criterios de aceptación del MVP en `docs/negocio/criterios/`, un archivo por área:
   - `00-datos-de-ejemplo.md`: conjunto único de datos (jugadores, mazos, manos, fila de mercado, vidas y situaciones S0 a S9).
   - `partida-y-red.md`: crear, unirse, invitaciones, tipos de partida, tiempo, desconexión, rendición, vistas filtradas.
   - `turno-y-habilidades.md`: preparación, turno, habilidades, elecciones, descarte forzado.
   - `combate-y-guardias.md`: combate, aturdir, guardias, objetivos.
   - `mercado.md`: compras, gemas de fuego, modificadores de compra, mercado agotado y multiplicador.
   - `fin-de-partida.md`: vida, tope, fatiga, motivos de fin, récords e historial.
   - `deshacer-y-registro.md`: registro, repetición, deshacer y puntos sin retorno.
   - `ia.md`: datos en JSON, determinismo, IA básica y partida contra la IA.
   - `partida-libre.md`: partida libre, 48 horas, movimientos pendientes.
   - `huecos-de-reglas.md`: criterios para los huecos pedidos en `docs/03-tareas.md` (sección 4), como propuestas pendientes del humano.
   - `trazabilidad.md`: tabla RF/DR/CL → CA y lo que quede sin cubrir.
2. Peticiones a @negocio de `docs/03-tareas.md`, sección 4:
   - `hero-realms-referencia.md`: descarte forzado (9.5), mercado (sección 8), preguntas abiertas (sección 13) y nota sobre el tope de vida.
   - `hero-realms-digital-vs-fisico.md`: sección 4 (alcance del MVP) y sección 5.
   - DO-04: propuesta del momento exacto del descarte forzado, en `huecos-de-reglas.md`.
3. `docs/negocio/nombres-de-cartas.md`: nombres en español de las 54 cartas distintas del mercado y las 5 básicas.

No toco `docs/02-diseno-solucion.md` (dueño: Arquitecto). Lo que deba cambiar ahí va como petición @arquitecto o decisión abierta en el informe final.

## Criterios de éxito

- Cada RF (RF-01 a RF-43) y cada DR (DR-01 a DR-53) del diseño tiene al menos un CA, y cada CL-01 a CL-26 también. Se comprueba con la tabla de `trazabilidad.md`.
- Cada CA usa los datos de `00-datos-de-ejemplo.md` y su resultado está recalculado contra ellos.
- Las reglas que el diseño no fija se marcan como **Propuesta** y no como hecho.
- markdownlint sin errores (lo corre la sesión principal: Negocio no usa la terminal).

## Supuestos

- Los nombres de las cartas en los criterios van en inglés, como identificador interno (RNF-07). La interfaz usará los de `nombres-de-cartas.md` cuando el humano los apruebe.
- Los valores de las cartas son los de `hero-realms-referencia.md`, sección 9. Los guardias marcados con (?) no se usan como guardias en los datos de ejemplo.
- El orden de los mazos de los datos de ejemplo se da como resultado de barajar; los tests construyen ese estado directamente o buscan la semilla que lo produce.
- Para DR-14 y DR-33 el set base no tiene cartas que los ejerciten; los datos de ejemplo incluyen dos cartas de prueba, que no forman parte del contenido del MVP.
- RNF-01 a RNF-08 no se exigen en esta tarea; se cubren solo los que tienen comportamiento observable (RNF-03, RNF-04, RNF-07, RNF-08).

## Decisiones abiertas

Se listan en el informe final y en `huecos-de-reglas.md` (propuestas P-01 en adelante).

## Correcciones de la ronda 1 del Revisor

- `00-datos-de-ejemplo.md`, S1: se reemplaza el "Máximo" falso por las cuatro combinaciones de los gastos de Street Thug y Tithe Priest. Ningún criterio usaba la frase vieja (CA-126 usa la combinación 7 G, 9 C, 2 V). S4 pasa a indicar partida con tiempo de 1 minuto.
- `mercado.md`, CA-306: la parte que depende de P-07 queda marcada como propuesta.
- `huecos-de-reglas.md`: CA-806 con el robo y el barajado completos (mazo 11, descarte 0); CA-807 indica partida con tiempo; CA-813 sin CL-04; P-06 amplía a elecciones pendientes (el coste pagado no se devuelve).
- `partida-y-red.md`: CA-011 con el estado de Street Thug (Propuesta P-06); CA-014 con la cuenta atrás como detalle de interfaz; título de CA-018.
- `deshacer-y-registro.md`, CA-516: enlace a la petición 4 de `trazabilidad.md`.
- `trazabilidad.md`: CL-04 solo con CA-133; §5 agrega CA-011, CA-131, CA-211 y CA-306.

## Correcciones por las aclaraciones del humano (H-1 a H-7)

El humano aclaró las reglas del turno (H-1 a H-6 son decisiones suyas; H-7 es un supuesto de la sesión, pendiente de confirmar). Están registradas en `criterios/huecos-de-reglas.md`, sección 0. No toco `docs/02-diseno-solucion.md`: los cambios van como peticiones 7 a 12 en `criterios/trazabilidad.md`, sección 6.

Cambios:

- `criterios/turno-y-habilidades.md`: CA-125 con la mano entera jugada (7 G y 4 C) y el sacrificio de Fire Gem en el aviso; "Cubre" con H-N en CA-107, CA-109 a CA-112 y CA-117; criterios nuevos CA-134 a CA-143 (turnos estrictos, no terminar con cartas en la mano, cartas robadas, "Jugar todas", marca "orden importa", gasto en cualquier momento, terminar con un sacrificio sin usar, mano visible en el turno del rival).
- `criterios/huecos-de-reglas.md`: sección 0 con H-1 a H-7; P-01 aceptada en parte por H-3; P-02 limitada a aliados simultáneos; P-03 reescrita para efectos con elección (la versión anterior contradecía H-7); P-04 sin "habilidades automáticas"; propuestas nuevas P-15 (orden de la IA), P-16 ("Jugar todas" con robos y elecciones), P-17 (tiempo agotado con cartas en la mano) y P-18 (rendirse con turnos estrictos). CA-803 y CA-804 reescritos (el gasto ya no es automático; el aliado con elección pregunta en el momento); CA-814 nuevo. Ninguna propuesta queda retirada.
- `criterios/deshacer-y-registro.md`: la secuencia R1 juega toda la mano (Command y el Ruby robado); CA-511 y CA-514 recalculados (Bruno 35 → 31).
- `criterios/mercado.md`: CA-308 juega toda la mano con Bribe al final.
- `criterios/ia.md`: nota sobre H-4 y H-5; CA-606 aclara que no sacrifica Influence aunque tenga la marca; CA-615 nuevo (gasto en cuanto juega el campeón, P-15).
- `criterios/partida-y-red.md`: CA-010 con P-17; CA-022 con H-1 y P-18.
- `criterios/00-datos-de-ejemplo.md`: convenciones del orden de la mano y de la marca; nota en S1; variante S9-G.
- `criterios/trazabilidad.md`: tabla 1.1 de H-1 a H-7, filas actualizadas y peticiones 7 a 12.
- `cartas-orden-importa.md` (nuevo): cartas con la marca, decididas y propuestas. `nombres-de-cartas.md` y `hero-realms-digital-vs-fisico.md` (sección 4) remiten a él.

Comprobación: revisé todos los archivos de criterios buscando gastos automáticos y turnos terminados con cartas en la mano. Los encontrados son CA-125, CA-308, CA-511, CA-514 (R1) y CA-803; los demás ya jugaban la mano entera o no terminaban el turno. Verificación por lectura; markdownlint lo corre la sesión principal.

## Vuelta atrás

`git revert` del merge. Solo documentación; ningún código depende todavía de estos archivos.
