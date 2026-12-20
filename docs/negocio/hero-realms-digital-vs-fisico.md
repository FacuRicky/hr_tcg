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

Propuesta, pendiente de que el humano la confirme:

| Aspecto | Propuesta para el MVP | Fuera del MVP |
|---|---|---|
| Modo | 1 vs 1 en línea entre dos jugadores humanos | IA, cooperativo, 4 jugadores, jefes |
| Reglas | Las del juego físico (ver la referencia) más D1 a D9 | — |
| Tienda | Fila de 5 cartas, mazo de mercado de 80 (decidido) | Otros largos de fila |
| Personajes | Mazo inicial genérico para los dos jugadores: 7 Gold, Ruby, Dagger, Shortsword y 50 de vida (decidido) | Siguiente etapa: las 5 clases con su mazo, su vida y sus poderes (habilidad y capacidad). Nombres provisionales en español: **el Clérigo** (Cleric), **el Guerrero** (Fighter), **el Explorador** (Ranger), **el Ladrón** (Thief) y **el Mago** (Wizard). Después: niveles, progresión y reserva. |
| Interfaz | Habilidades automáticas, avisos y confirmación automática | Deshacer (requiere guardar el historial de estados; conviene diseñarlo desde el principio aunque se implemente después) |

## 5. Preguntas abiertas

1. ~~D11, tienda reducida~~: resuelto, la fila tiene 5 cartas.
2. ~~Mazo del MVP~~: resuelto, se usa el genérico. Para la etapa de clases queda abierto si se parte de las cartas físicas o de las versiones digitales, que no están documentadas públicamente.
3. ¿Se usa el mismo número de turno para la fatiga (40) y cuánto daño hace? La fuente oficial no da la cantidad de daño.

## Fuentes

- [Comparación oficial entre el juego digital y el físico (Wise Wizard Games)](https://www.wisewizardgames.com/news/hero-realms-digital-game-comparison-with-the-physical-hero-realms-deckbuilding-game).
- [Actualización del 8 de marzo de 2022: tope de vida, temporizador, arco y flechas](https://herorealms.com/news/hero-realms-update-coming-tuesday-8th-march).
- [Introducing Reserve treasures (marzo de 2024)](https://herorealms.com/news/introducing-reserve-treasures).
- [Listado de noticias de Hero Realms](https://herorealms.com/news): expansiones digitales, Arena y torneos.
- [Reseña de Board Game Gumbo (julio de 2021)](https://boardgamegumbo.wordpress.com/2021/07/22/hero-realms-digital/).
- [Documentación de Lua del motor digital (agentc13)](https://github.com/agentc13/hero-realms-lua-scripts/blob/main/Lua_documentation.md).
- [Noticia de Star Realms sobre el botón de deshacer](https://starrealms.com/news/202609-sneak-peek).

El contenido de las fuentes está parafraseado y resumido por motivos de licencia.
