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

## Segunda corrección por decisiones del humano (H-8 a H-13)

El humano confirmó H-7 y decidió H-8 a H-13, que reemplazan lo que contradigan de H-4, H-5 y de la lista anterior de `cartas-orden-importa.md`. Las interpretaciones de la sesión que el humano tiene que confirmar quedan como I-1 a I-5 en `criterios/huecos-de-reglas.md`, sección 0.1. No toco `docs/02-diseno-solucion.md`: los cambios van como peticiones 7 y 9 (reescritas) y 13 a 15 (nuevas) en `criterios/trazabilidad.md`, sección 6.

Cambios:

- `cartas-orden-importa.md` (v2): la marca la llevan solo las 7 cartas de H-12 (Death Touch, The Rot, Dark Reward, Life Drain, Lys, Krythos, Tyrannor). Las 20 que antes llevaban marca o eran propuestas quedan sin marca, con una línea de motivo (I-2).
- `criterios/huecos-de-reglas.md` (v3): sección 0 con H-1 a H-13 (H-4 corregida por H-8, H-5 reemplazada por H-13, H-7 confirmado) y sección 0.1 con I-1 a I-5. P-02 retirada; P-03 reducida a "con una elección pendiente solo se puede resolver o rendirse"; P-12 cambiada (la IA rechaza los "puedes sacrificar"); P-15 y P-16 actualizadas; P-19 y P-20 nuevas. CA-802 sin orden entre aliados; CA-803, CA-804, CA-807, CA-809 y CA-814 ajustados; CA-815 y CA-816 nuevos.
- `criterios/turno-y-habilidades.md` (v3): CA-125 avisa solo de los gastos (y, con I-5, del combate y las compras), sin Fire Gem; CA-142 reescrito (un autosacrificio sin usar no genera aviso); CA-138 y CA-139 reescritos (Fire Gem sin marca; Death Touch cancela "Jugar todas"); H-4 → H-8 en "Cubre" de CA-109 a CA-112, CA-117 y CA-141; CA-119 y CA-135 con H-12 y H-11. Nuevos: CA-144 (contadores), CA-145 (resaltado), CA-146 y CA-147 (no atacar con cartas en la mano), CA-148 (recálculo, I-1), CA-149 (autosacrificio al final), CA-150 ("Jugar todas" se detiene al robar una carta con la marca).
- `criterios/deshacer-y-registro.md` (v3): R1, CA-508, CA-509 y CA-514 recalculados para atacar con la mano vacía (estado S7-J: 8 G, 8 C; Bruno sigue terminando en 31); CA-510 juega la mano antes; CA-503 con I-3; CA-518 nuevo (sacrificar otra carta no se deshace).
- `criterios/combate-y-guardias.md` (v2): nota de H-11 y la carta robada por Fire Bomb en CA-208.
- `criterios/mercado.md` (v2): CA-314 juega toda la mano antes de atacar a Rasmus.
- `criterios/ia.md` (v3): introducción con H-8, H-11 a H-13; CA-606 sin la marca de Influence; CA-609 con H-11; CA-611 con P-12 cambiada; CA-616 nuevo (Death Touch en la mano: la IA no se detiene, no sacrifica y ataca con la mano vacía).
- `criterios/partida-libre.md`: CA-701 juega la mano antes de atacar.
- `criterios/00-datos-de-ejemplo.md` (v3): convenciones de H-11 y de la marca; notas de S1 y S1-TO; variantes nuevas S3-W, S4-W, S7-DT y S9-DT; totales de S7 con la mano jugada.
- `criterios/trazabilidad.md` (v3): tabla 1.1 con H-1 a H-13 e I-1 a I-5; filas de RF, DR y CL actualizadas; peticiones 7 y 9 reescritas, 3 y 11 ajustadas, 13 a 15 nuevas.
- `hero-realms-digital-vs-fisico.md` (sección 4) y `nombres-de-cartas.md`: referencias a H-8 a H-13.

Comprobación (por lectura, sin terminal): revisé los ataques de todos los criterios. Atacaban con cartas en la mano R1, CA-508, CA-509 (deshacer) y CA-314 (mercado); quedan corregidos. CA-807, CA-510 y CA-701 no lo decían y ahora lo dicen. Los demás ataques ya partían de la mano jugada. markdownlint lo corre la sesión principal.

## Cierre (decisiones finales del humano)

Decisiones:

1. **H-12 cambia:** sacrificar una carta (la propia o cualquier otra de la mano o del descarte) se puede deshacer mientras no termine el turno. Solo son irreversibles las acciones que modifican el mazo (robar, revelar, barajar) o la tienda (comprar de la fila). DR-51 se mantiene. Consecuencias: P-10 se invierte (comprar de la fila con el mazo de mercado vacío es irreversible) y P-19 queda retirada.
2. La marca "orden importa" se mantiene en las 7 cartas que sacrifican otra carta; el motivo es que el jugador puede querer sacrificar una carta que todavía está en su mano.
3. Gold se llama **Oro**.
4. Aprobadas: I-1 a I-5, P-01, P-03 a P-09, P-11 a P-18, P-20, y los nombres de cartas y facciones.

Cambios:

- `criterios/huecos-de-reglas.md` (v4): H-12 y H-13 reescritas; I-1 a I-5 aprobadas (I-3 amplía al sacrificio de otra carta); tabla de propuestas con columna de estado; P-10 invertida, P-19 retirada, P-12 sin el motivo de la irreversibilidad; CA-812 invertido (no se deshace); CA-815 sin P-19; CA-801 sin "aceptada en parte".
- `criterios/deshacer-y-registro.md` (v4): CA-518 pasa a "sacrificar otra carta se puede deshacer" y la introducción lista los puntos sin retorno.
- `criterios/turno-y-habilidades.md` (v4): CA-119 (el sacrificio se deshace); marcas **Propuesta** e **Interpretación** reemplazadas por la cita de la decisión en CA-125, CA-131, CA-134, CA-135, CA-139, CA-140, CA-148, CA-149 y CA-150.
- `criterios/partida-y-red.md`, `ia.md`, `mercado.md`, `combate-y-guardias.md` y `partida-libre.md`: cabeceras y criterios sin marca de propuesta (CA-010, CA-011, CA-017, CA-022, CA-610, CA-611, CA-615, CA-616, CA-306, CA-307, CA-308, CA-211, CA-707).
- `criterios/trazabilidad.md` (v4): 1.1 con I-1 a I-5 aprobadas y H-12 con CA-812; DR-50 y CL-24 actualizados; §5 sin pendientes; peticiones 3, 6, 7, 8, 9, 12, 13 y 14 ajustadas (la 14 ya no suma H-12 a DR-50 y agrega la compra de la fila con el mazo de mercado vacío).
- `cartas-orden-importa.md` (v3): motivo nuevo de la marca, sin irreversibilidad; I-2 aprobada.
- `nombres-de-cartas.md`: aprobado, Gold → Oro.
- `hero-realms-digital-vs-fisico.md` (sección 4, fila Deshacer, y sección 5, punto 4) y `hero-realms-referencia.md` (introducción): referencias actualizadas.

Supuesto de esta corrección: en CA-518, la elección del sacrificio forma parte de la jugada de Death Touch, así que un deshacer revierte las dos juntas (coherente con P-03: no hay estado intermedio con una elección pendiente). Lo confirma el contrato (T-007).

Comprobación (por lectura, sin terminal): revisé todos los archivos de `docs/negocio/` buscando "Propuesta", "Interpretación", "pendiente", "Moneda" y "punto sin retorno" junto a un sacrificio. No queda ningún criterio marcado como propuesta pendiente. markdownlint lo corre la sesión principal.

## Vuelta atrás

`git revert` del merge. Solo documentación; ningún código depende todavía de estos archivos.
