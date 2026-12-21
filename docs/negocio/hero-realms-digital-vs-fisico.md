# Hero Realms: diferencias entre el juego digital y el físico

Complementa a `hero-realms-referencia.md`, que describe el juego físico. Este documento reúne lo que cambia en el videojuego (Steam, iOS y Android) y los motivos que dio Wise Wizard Games. El MVP del proyecto es **el juego digital en 1 vs 1**.

Cada punto indica su nivel de confirmación: **[oficial]** si lo publicó Wise Wizard Games, **[comunidad]** si sale de reseñas o foros, **[sin confirmar]** si hay que verificarlo jugando.

## 1. Cambios de reglas

| # | Cambio | Físico | Digital | Motivo declarado | Fuente |
|---|---|---|---|---|---|
| D1 | **Tope de vida** | La vida no tiene máximo | No se puede superar la vida inicial del personaje. Ese máximo sube al mejorar al personaje. | Las partidas con mucha curación se estancaban y el Cleric dominaba, sobre todo contra el Fighter. Se busca que la curación temprana sirva para recuperar daño, pero que siempre haya que derrotar al rival. | [oficial] comparación y actualización del 8-mar-2022 |
| D2 | **Fatiga** | No existe | A partir del turno 40, los jugadores empiezan a recibir daño hasta que termina la partida | Que toda partida tenga un final. La meta es que un jugador experimentado termine en unos 10 minutos. | [oficial] comparación y actualización del 8-mar-2022 |
| D3 | **Descarte forzado en tu propio turno** | El afectado descarta en el turno del rival (ver la regla física) | Si un rival te obliga a descartar, eliges qué descartar al comienzo de **tu** turno | Atajo de interfaz: menos esperas y menos interrupciones, igual que en Star Realms digital | [oficial] comparación |
| D4 | **Habilidades automáticas** | Gasto y aliado se activan a mano | La mayoría de las habilidades de campeones y de aliado se activan solas | Menos clics | [oficial] comparación |
| D5 | **Solo se aplica el último modificador de compra** | Varios efectos de compra se podrían combinar | Si varios efectos cambian cómo compras una carta, solo vale el más reciente. Por ejemplo, Heist y Deception no se combinan para llevar a la mano una carta del descarte rival. | Evitar combinaciones ambiguas o rotas | [oficial] comparación |
| D6 | **El orden de arco y flechas no importa** | Importa el orden en que se juegan | No importa | Simplificar el Ranger | [oficial] actualización del 8-mar-2022 |
| D7 | **Selecciones confirmadas automáticamente** | — | Si solo hay una elección posible, se confirma sola | Menos clics | [oficial] actualización del 8-mar-2022 |
| D8 | **Temporizador en tiempo real** | No existe | Reloj por jugador, igual que en Star Realms | Ritmo en las partidas en línea | [oficial] actualización del 8-mar-2022 |
| D9 | **Avisos antes de terminar el turno** | — | Aviso si quedan habilidades sin usar o si hay algo comprable en el mercado. También hay un botón de jugar todo que después pasa a atacar y a terminar el turno. | Evitar errores al jugar rápido | [comunidad] reseña de Board Game Gumbo, 2021 |
| D10 | **Deshacer** | Se acuerda en la mesa | Existe botón de deshacer | Comodidad | [oficial] noticia de Star Realms 2026, que dice que el botón viene de Hero Realms |
| D11 | **Tienda reducida** | Fila de 5 cartas y mazo de mercado de 80 | **[sin confirmar]** No encontré una fuente que lo explique. El motor digital permite cambiar el largo de la fila de mercado (`setMarketLengthEffect` en su documentación de Lua). | — | **Decisión del humano:** el MVP usa una fila de **5 cartas**, como el juego físico. El largo de la fila será un parámetro de la partida para poder probar otros valores al equilibrar. |

## 2. Personajes y progresión

- **Clases obligatorias [oficial].** En el juego físico, el modo base usa el mismo mazo inicial para todos. En el digital, cada jugador usa siempre una clase con mazo inicial propio, una habilidad (skill), una capacidad (ability) y su propia vida inicial.
- **Hay 5 clases originales:** Cleric, Fighter, Ranger, Thief y Wizard. Más tarde se agregaron otras, como Druid y Monk, como compras dentro del juego.
- **Niveles [oficial].** Cada personaje sube de nivel por separado al jugar. Al subir, mejora su mazo, sus habilidades y su vida. Las clases y mejoras digitales **no son idénticas** a las físicas, y el estudio las sube o baja de poder según cómo evoluciona el juego, permitiendo reasignar las mejoras.
- **Reserva [oficial, marzo de 2024].** Desde el nivel 13, la mayoría de las mejoras empiezan en una pila de reserva en lugar del mazo. Entran una por una, cada vez que se baraja el descarte. El motivo: a niveles altos la partida dependía más del mazo inicial que de las compras, y la reserva mantiene la construcción del mazo como parte central.
- **Expansiones digitales [oficial].** Paquetes que agregan cartas al mazo de mercado (por ejemplo, Dungeons Promos 1 agrega 40) y suben el nivel máximo.

## 3. Modos de juego digitales [oficial]

| Modo | Rival | Descripción |
|---|---|---|
| Duel | IA | Con personajes offline. Se elige la dificultad y se enfrenta un personaje aleatorio del mismo nivel. Da experiencia. |
| Pit Fight | IA | El personaje empieza de cero, sube de nivel con cada victoria y la primera derrota termina la racha |
| Campaign | IA | Campaña con escenarios adaptados |
| Player vs Player | Humano | Partidas en línea con emparejamiento por rango y nivel. Opcionalmente se puede bajar de nivel para emparejar con un rival de menor nivel. |
| Cooperative | IA (jefe) junto a un humano | Escenarios predefinidos contra un jefe. Se puede curar al aliado y atacar a los esbirros de su lado. |
| Arena | Humano | Torneo semanal (desde junio de 2023) |

## 4. Qué entra en el MVP

Decidido por el humano. El detalle normativo está en `docs/02-diseno-solucion.md`; los números D-NN son las decisiones de su sección 10.1.

| Aspecto | En el MVP | Fuera del MVP |
|---|---|---|
| Modo | 1 vs 1 en línea entre dos humanos, y 1 vs 1 contra una IA básica en el mismo PC (D-10, D-22) | Cooperativo, 2 vs 2, 4 jugadores, jefes, IA más inteligente |
| Reglas | Las del juego físico (ver la referencia) más D1, D2, D3, D4, D5, D7 y D9 (D-05). D4 solo para los aliados (H-7): el gasto y el autosacrificio son siempre manuales (H-8). Turnos estrictos (H-1), obligación de jugar toda la mano (H-2) y no atacar con cartas en la mano (H-11), decisiones del humano en `criterios/huecos-de-reglas.md`, sección 0 | D6 (arco y flechas): solo tiene sentido con el Ranger, que no está en el MVP (D-06) |
| Tienda | Fila de 5 cartas, configurable, y mazo de mercado de 80 (D-04). Con el mazo de mercado agotado, multiplicador de daño x2 y luego x3 (D-11, D-19) | Otros largos de fila como valor por defecto |
| Personajes | Mazo inicial genérico para los dos jugadores: 7 Gold, Ruby, Dagger, Shortsword y 50 de vida (D-03) | Siguiente etapa: las 5 clases con su mazo, su vida y sus poderes (habilidad y capacidad). Nombres provisionales en español: **el Clérigo** (Cleric), **el Guerrero** (Fighter), **el Explorador** (Ranger), **el Ladrón** (Thief) y **el Mago** (Wizard) (D-08). Después: niveles, progresión y reserva. |
| Fatiga (D2) | Desde el turno 40, 1 de daño fijo al comienzo de cada turno, multiplicado si el mercado está agotado (D-17, D-18) | Daño creciente |
| Temporizador (D8) | Con otra forma: partida con tiempo por turno (40 s, 1 min o 3 min) o partida libre, sin límite por turno y con 48 horas como máximo (D-09). No es el reloj por jugador del digital. | Reloj por jugador |
| Interfaz | Efectos de arriba de la carta aplicados al jugarla (H-3), aliados automáticos (H-7), gasto y autosacrificio manuales (H-8), contadores de oro y combate (H-9), campeones con gasto disponible resaltados (H-10), aviso antes de terminar el turno solo por gastos sin usar, nunca por autosacrificios (H-8), confirmación automática de la única opción y botón "Jugar todas", que se cancela si hay en la mano una carta con la marca "orden importa" (H-2, H-13; `cartas-orden-importa.md`) | Que el botón pase solo a atacar y a terminar el turno, como en el digital (D9) |
| Deshacer (D10) | Entra en el MVP, hasta el último punto sin retorno del turno: comprar de la fila (también con el mazo de mercado vacío), robar, revelar, barajar o usar el azar (D-29, H-12). Comprar una gema de fuego y cualquier sacrificio, el de la propia carta o el de otra de la mano o del descarte, se pueden deshacer (H-12). | — |
| Registro | Registro exacto de cada turno y repetición del turno del rival (D-28) | — |

## 5. Preguntas abiertas

1. ~~D11, tienda reducida~~: resuelto, la fila tiene 5 cartas.
2. ~~Mazo del MVP~~: resuelto, se usa el genérico. Para la etapa de clases queda abierto si se parte de las cartas físicas o de las versiones digitales, que no están documentadas públicamente.
3. ~~Turno y daño de la fatiga~~: resuelto, desde el turno 40 con 1 de daño fijo (D-18). La fuente oficial no da la cantidad de daño del juego digital; el valor del proyecto es una decisión propia.
4. ~~D3, momento exacto del descarte en el turno propio~~: resuelto, P-04 de `criterios/huecos-de-reglas.md`, aprobada por el humano.

## Fuentes

- [Comparación oficial entre el juego digital y el físico (Wise Wizard Games)](https://www.wisewizardgames.com/news/hero-realms-digital-game-comparison-with-the-physical-hero-realms-deckbuilding-game).
- [Actualización del 8 de marzo de 2022: tope de vida, temporizador, arco y flechas](https://herorealms.com/news/hero-realms-update-coming-tuesday-8th-march).
- [Introducing Reserve treasures (marzo de 2024)](https://herorealms.com/news/introducing-reserve-treasures).
- [Listado de noticias de Hero Realms](https://herorealms.com/news): expansiones digitales, Arena y torneos.
- [Reseña de Board Game Gumbo (julio de 2021)](https://boardgamegumbo.wordpress.com/2021/07/22/hero-realms-digital/).
- [Documentación de Lua del motor digital (agentc13)](https://github.com/agentc13/hero-realms-lua-scripts/blob/main/Lua_documentation.md).
- [Noticia de Star Realms sobre el botón de deshacer](https://starrealms.com/news/202609-sneak-peek).

El contenido de las fuentes está parafraseado y resumido por motivos de licencia.
