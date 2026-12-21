# Datos de ejemplo de los criterios de aceptación

Estado: v3 (T-005, revisado con H-8 a H-13; se agregan las variantes S1-TO con la marca, S3-W, S4-W y S7-DT). Dueño: agente Negocio.

Todos los criterios de `docs/negocio/criterios/` usan estos datos. Cada resultado de un criterio está calculado a partir de una situación de este archivo. Si se cambia un dato aquí, hay que recalcular los criterios que lo usan (la columna "Usada en" lo indica).

Convenciones:

- **G** = oro, **C** = combate, **V** = vida. "Reserva" son las reservas de oro y combate del turno.
- Los nombres de las cartas van en inglés, como identificador interno (RNF-07). Los valores son los de `hero-realms-referencia.md`, sección 9. Los nombres en español están en `../nombres-de-cartas.md`.
- Los mazos se listan desde la carta de arriba. Su orden es el resultado de barajar: los tests construyen ese estado directamente o buscan la semilla que lo produce.
- Los guardias marcados con (?) en la referencia no se usan como guardias en estos datos.
- "Fila" lista las posiciones 1 a 5, de izquierda a derecha.
- La mano se lista en su orden, que es el que usa el botón "Jugar todas" (H-2). Las cartas robadas durante el turno se agregan al final (P-16).
- Todos los jugadores juegan toda su mano antes de terminar el turno (H-2) y antes de atacar (H-11). Los gastos y autosacrificios solo se usan cuando el criterio lo dice (H-8); los aliados se aplican solos (H-7).
- **Marca "orden importa"** (H-13) entre las cartas de 1.1: solo la lleva Death Touch, porque sacrifica otra carta (H-12). Fire Gem, Influence y Fire Bomb (autosacrificio) y las demás no la llevan (I-2). Lista completa: `../cartas-orden-importa.md`.

## 1. Datos comunes

| Dato | Valor |
|---|---|
| Jugador J1 | **Ana**, anfitriona (crea la partida) |
| Jugador J2 | **Bruno**, invitado |
| Vida inicial | 50 cada uno |
| Mazo inicial | 7 Gold, 1 Ruby, 1 Dagger, 1 Shortsword |
| Largo de la fila | 5 |
| Gemas de fuego | 16 al empezar |
| Semilla | 1234 |
| Turno de inicio de la fatiga | 40, daño 1 |
| Partida con tiempo de ejemplo | límite por turno de 1 minuto (60 s) |

### 1.1 Cartas que usan los criterios

| Carta | Facción | Tipo | Coste | Def | Efecto |
|---|---|---|---|---|---|
| Gold | — | Objeto | 0 | — | +1 G |
| Ruby | — | Objeto | 0 | — | +2 G |
| Dagger | — | Objeto | 0 | — | +1 C |
| Shortsword | — | Objeto | 0 | — | +2 C |
| Fire Gem | — | Objeto | 2 | — | +2 G. Sacrificio: +3 C |
| Taxation | Imperial | Acción | 1 | — | +2 G. Aliado: +6 V |
| Rally the Troops | Imperial | Acción | 4 | — | +5 C, +5 V. Aliado: prepara un campeón |
| Command | Imperial | Acción | 5 | — | +2 G, +3 C, +4 V, roba 1 |
| Tithe Priest | Imperial | Campeón | 2 | 3 | Gasto: +1 G, o +1 V por cada campeón tuyo en juego |
| Man-at-Arms | Imperial | Campeón | 3 | 4, guardia | Gasto: +2 C y +1 C por cada otro guardia tuyo en juego |
| Darian, War Mage | Imperial | Campeón | 4 | 5 | Gasto: +3 C o +4 V |
| Profit | Guild | Acción | 1 | — | +2 G. Aliado: +4 C |
| Bribe | Guild | Acción | 3 | — | +3 G. Aliado: la próxima acción que compres este turno va encima de tu mazo |
| Death Threat | Guild | Acción | 3 | — | +1 C, roba 1. Aliado: aturde a un campeón objetivo |
| Hit Job | Guild | Acción | 4 | — | +7 C. Aliado: aturde a un campeón objetivo |
| Deception | Guild | Acción | 5 | — | +2 G, roba 1. Aliado: la próxima carta que compres este turno va a tu mano |
| Fire Bomb | Guild | Acción | 8 | — | +8 C, aturde a un campeón objetivo, roba 1. Sacrificio: +5 C |
| Street Thug | Guild | Campeón | 3 | 4 | Gasto: +1 G o +2 C |
| Rasmus, the Smuggler | Guild | Campeón | 4 | 5 | Gasto: +2 G. Aliado: la próxima carta que compres este turno va encima de tu mazo |
| Death Touch | Necros | Acción | 1 | — | +2 C. Puedes sacrificar una carta de tu mano o descarte. Aliado: +2 C |
| Influence | Necros | Acción | 2 | — | +3 G. Sacrificio: +3 C |
| Dark Energy | Necros | Acción | 4 | — | +7 C. Aliado: roba 1 |
| Death Cultist | Necros | Campeón | 2 | 3, guardia | Gasto: +2 C |
| Rayla, Endweaver | Necros | Campeón | 4 | 4 | Gasto: +3 C. Aliado: roba 1 |
| Spark | Wild | Acción | 1 | — | +3 C. Un rival elegido descarta 1. Aliado: +2 C |
| Elven Curse | Wild | Acción | 3 | — | +6 C. Un rival elegido descarta 1. Aliado: +3 C |
| Wolf Shaman | Wild | Campeón | 2 | 4 | Gasto: +2 C y +1 C por cada otra carta Wild tuya en juego |
| Orc Grunt | Wild | Campeón | 3 | 3, guardia | Gasto: +2 C. Aliado: roba 1 |

### 1.2 Cartas de prueba (no son contenido del MVP)

El set base no tiene cartas que ejerciten DR-14 ni los efectos sin objetivo de DR-33. Estas dos cartas existen solo en los datos de tests (RF-40 permite cargarlas desde JSON):

| Carta | Tipo | Coste | Efecto |
|---|---|---|---|
| PRUEBA-Terremoto | Acción, sin facción | 0 | Aturde a todos los campeones rivales (efecto sin objetivo) |
| PRUEBA-Emboscada | Acción, sin facción | 0 | Gasta a un campeón rival objetivo |

### 1.3 Filas de mercado

| Fila | Pos. 1 | Pos. 2 | Pos. 3 | Pos. 4 | Pos. 5 | Mazo de mercado (de arriba abajo) |
|---|---|---|---|---|---|---|
| FILA-0 | Profit (1) | Death Cultist (2) | Man-at-Arms (3) | Spark (1) | Street Thug (3) | 75 cartas: Taxation, Rayla, Influence, ... |
| FILA-A | Taxation (1) | Bribe (3) | Death Cultist (2) | Spark (1) | Rayla (4) | 60 cartas: Orc Grunt, Influence, Wolf Shaman, ... |
| FILA-Z | Profit (1) | Influence (2) | Orc Grunt (3) | Wolf Shaman (2) | Hit Job (4) | 1 carta: Command |

## 2. Situaciones

### S0 Preparación y primeros turnos

Partida con tiempo, 1 minuto. Semilla 1234. El sorteo da que empieza Ana (turno 1).

| Zona | Ana | Bruno |
|---|---|---|
| Mazo barajado | Gold, Gold, Ruby, Gold, Dagger, Gold, Gold, Shortsword, Gold, Gold | Gold, Gold, Gold, Shortsword, Gold, Gold, Gold, Ruby, Dagger, Gold |
| Mano inicial | 3 cartas: Gold, Gold, Ruby | 5 cartas: Gold, Gold, Gold, Shortsword, Gold |
| Mazo tras robar | 7: Gold, Dagger, Gold, Gold, Shortsword, Gold, Gold | 5: Gold, Gold, Ruby, Dagger, Gold |
| Vida | 50 | 50 |

Mercado: FILA-0. Gemas: 16. Pila de sacrificio vacía.

Secuencia de referencia:

1. **Turno 1, Ana.** Juega Gold, Gold y Ruby: reserva 4 G. Compra Man-at-Arms (3): reserva 1 G; Taxation pasa a la posición 3. Termina el turno: pierde 1 G; descarte = Gold, Gold, Ruby, Man-at-Arms (4 cartas); roba Gold, Dagger, Gold, Gold, Shortsword; mazo = Gold, Gold (2 cartas).
2. **Turno 2, Bruno.** Juega sus 5 cartas: 4 G y 2 C. Ataca a Ana con 2: Ana queda en 48. Compra Street Thug (3): Rayla pasa a la posición 5. Compra Profit (1): Influence pasa a la posición 1. Termina el turno.
3. **Turno 3, Ana.** Juega sus 5 cartas: 3 G y 3 C. Ataca a Bruno con 3: Bruno queda en 47. Compra Death Cultist (2) y pierde 1 G. En la fase de robo: el descarte tiene 10 cartas (las 4 del turno 1, las 5 jugadas y Death Cultist); roba Gold y Gold, el mazo queda vacío, baraja las 10 del descarte como mazo nuevo y roba 3 más. Termina con 5 cartas en la mano, mazo de 7 y descarte vacío.

Usada en: turno-y-habilidades, partida-y-red.

### S1 Habilidades

Turno 9, juega Ana. Partida con tiempo, 1 minuto. Multiplicador x1.

| Zona | Ana | Bruno |
|---|---|---|
| Vida | 38 | 41 |
| Mano | Gold, Ruby, Profit, Tithe Priest, Fire Gem | 5 cartas: Gold, Gold, Gold, Ruby, Dagger (oculta para Ana) |
| En juego | Street Thug (preparado) | nada |
| Mazo | 4: Gold, Taxation, Gold, Dagger | 7 |
| Descarte | 6: Gold, Gold, Gold, Shortsword, Gold, Influence | 6 |
| Reserva | 0 G, 0 C | — |

Mercado: FILA-A. Gemas: 12. Pila de sacrificio: 1 carta (Gold).

Ninguna carta de esta mano lleva la marca "orden importa": "Jugar todas" juega las cinco (CA-138).

Valores calculados (si Ana hace todo): Gold y Ruby dan 3 G; Profit da 2 G y su aliado 4 C (Street Thug es del Guild); Fire Gem da 2 G y, sacrificada, 3 C; Street Thug da 1 G o 2 C; Tithe Priest da 1 G o 2 V (2 campeones en juego). Según lo que elija en los dos gastos, el turno da una de estas cuatro combinaciones:

| Street Thug | Tithe Priest | Total |
|---|---|---|
| +2 C | +2 V | 7 G, 9 C, 2 V |
| +2 C | +1 G | 8 G, 9 C |
| +1 G | +2 V | 8 G, 7 C, 2 V |
| +1 G | +1 G | 9 G, 7 C |

Variantes: **S1-DT** (Death Threat en lugar de Ruby), **S1-TO** (Death Touch en lugar de Gold: mano Death Touch, Ruby, Profit, Tithe Priest, Fire Gem; Death Touch lleva la marca, CA-139). En S1-TO, si Ana juega todo: Death Touch 2 C (sin aliado: no hay otra carta Necros suya en juego), Ruby 2 G, Profit 2 G y 4 C, Fire Gem 2 G: total 6 G y 6 C.

### S2 Combate y guardias

Turno 13, juega Ana. Multiplicador x1. Bruno jugó Wolf Shaman en su turno 12.

| Zona | Ana | Bruno |
|---|---|---|
| Vida | 30 | 25 |
| Mano | Shortsword, Dagger, Dark Energy, Gold, Gold | oculta |
| En juego | Tithe Priest (preparado) | Orc Grunt (guardia, def 3), Man-at-Arms (guardia, def 4), Wolf Shaman (def 4), los tres preparados |
| Mazo | 5: Gold, Gold, Ruby, Gold, Fire Gem | 6 |

Tras jugar su mano, Ana tiene 2 G y 10 C (Dark Energy no tiene aliado: no hay otra carta Necros de Ana en juego).

Variantes: **S2-FB** (Fire Bomb en lugar de Dark Energy: tras jugar la mano, 2 G y 11 C, más el aturdimiento y el robo de Fire Bomb), **S2-UG** (Bruno sin Man-at-Arms: su único guardia es Orc Grunt), **S2-PR** (Ana tiene además PRUEBA-Terremoto o PRUEBA-Emboscada en la mano), **S2-F** (los mismos campeones de Bruno, preparados, y Bruno con 25 de vida, al comenzar Bruno el turno 40 con el multiplicador en x1).

### S3 Mercado y modificadores de compra

Turno 17, juega Ana. Multiplicador x1.

| Zona | Ana |
|---|---|
| Vida | 35 |
| Mano | Bribe, Deception, Gold, Gold, Ruby |
| En juego | Street Thug (preparado) |
| Mazo | 3: Gold, Dagger, Gold |
| Descarte | 5: Gold, Gold, Shortsword, Gold, Taxation |

Mercado: FILA-A. Gemas: 12. Si Ana juega todo: Bribe 3 G, Deception 2 G (y roba el Gold de arriba del mazo), Gold y Gold 2 G, Ruby 2 G, el Gold robado 1 G: total 10 G.

Variantes: **S3-SG** (pila de gemas en 0 y Fire Gem en la mano de Ana en lugar de Ruby), **S3-W** (Ana tiene además Wolf Shaman en juego, preparado; CA-816).

### S4 Descarte forzado

Partida con tiempo, 1 minuto. Turno 15, juega Ana; después, turno 16 de Bruno.

| Zona | Ana | Bruno |
|---|---|---|
| Vida | 33 | 20 |
| Mano | Spark, Elven Curse, Gold, Gold, Gold | Gold, Gold, Ruby, Influence, Orc Grunt (robadas al final del turno 14) |
| En juego | nada | nada |
| Mazo | 6 | 4 |
| Descarte | 4 | 7 |

Si Ana juega Spark y después Elven Curse: Spark 3 C, Elven Curse 6 C, aliado de Spark 2 C, aliado de Elven Curse 3 C: total 14 C y 3 G. Bruno queda con 2 descartes pendientes.

Variantes: **S4-V** (al final del turno 14 el mazo y el descarte de Bruno estaban vacíos: empieza el turno 16 con la mano vacía), **S4-W** (Ana tiene Wolf Shaman en juego, preparado; Bruno no tiene campeones. Si Ana juega todo y usa el gasto de Wolf Shaman: Spark 3 C y su aliado 2 C, Elven Curse 6 C y su aliado 3 C, Wolf Shaman 2 C más 1 C por cada una de las 2 cartas Wild jugadas, y 3 G: total 3 G y 18 C; CA-148).

### S5 Fin de partida y tope de vida

Turno 21, juega Ana. Multiplicador x1.

| Zona | Ana | Bruno |
|---|---|---|
| Vida | 47 | 6 |
| Mano | Taxation, Shortsword, Dark Energy, Gold, Gold | oculta |
| En juego | Tithe Priest (preparado) | nada |

Si Ana juega todo: Taxation 2 G y su aliado 6 V (Tithe Priest es Imperial), Shortsword 2 C, Dark Energy 7 C, Gold y Gold 2 G: total 4 G y 9 C.

Variante: **S5-RT** (Rally the Troops en lugar de Dark Energy: total 4 G y 7 C).

### S6 Mercado agotado y fatiga

**Turno 39**, juega Ana. Multiplicador x1. Mercado: FILA-Z (queda 1 carta en el mazo de mercado: Command).

| Zona | Ana | Bruno |
|---|---|---|
| Vida | 24 | 30 |
| Reserva tras jugar su mano | 5 G, 4 C | — |
| En juego | nada | Darian, War Mage (def 5, preparado). Sin guardias. |

**Turno 40**, juega Bruno. Juega Rasmus, the Smuggler (def 5), que queda en juego al terminar su turno. No ataca a Ana.

**Turno 41**, juega Ana. Tiene en la mano Shortsword, Taxation, Gold, Gold y Tithe Priest. Si juega todo: 2 C y 4 G, y el aliado de Taxation da 6 V (Tithe Priest es Imperial).

Variante: **S6-N** (el mazo de mercado tiene 20 cartas: el mercado no se agota en estos turnos y el multiplicador sigue en x1).

### S7 Deshacer y registro

Turno 11, juega Ana. Partida con tiempo, 1 minuto. Multiplicador x1.

| Zona | Ana | Bruno |
|---|---|---|
| Vida | 40 | 35 |
| Mano | Fire Gem, Gold, Command, Shortsword, Gold | oculta |
| En juego | nada | Wolf Shaman (def 4, preparado). Sin guardias. |
| Mazo | 3: Ruby, Gold, Dagger | 7 |
| Descarte | 8 | 5 |

Mercado: FILA-A. Gemas: 12.

Si Ana juega toda la mano en su orden (Fire Gem, Gold, Command, que roba Ruby, Shortsword, Gold y el Ruby robado): 8 G, 5 C y vida 44.

Variantes: **S7-V** (mazo y descarte de Ana vacíos; el resto de sus cartas fueron sacrificadas antes), **S7-M** (mazo de Ana vacío y descarte de 8 cartas), **S7-DT** (mazo de Ana: Death Touch, Gold, Dagger, en lugar de Ruby, Gold, Dagger; CA-150).

### S8 Partida libre

Partida libre creada por Ana el **2026-03-01 a las 10:00 UTC**. Vence el **2026-03-03 a las 10:00 UTC**.

- Último estado sincronizado: terminó el turno 12 de Bruno. Ana tiene 31 de vida y Bruno 28.
- Turno 13: le toca a Ana. Con su mano, Ana tiene 5 C y Bruno no tiene guardias.

### S9 IA básica

Turno 8, juega la IA (en el lugar de Bruno). Multiplicador x1. Mercado: FILA-A. Gemas: 12.

| Zona | Ana | IA |
|---|---|---|
| Vida | 30 | 34 |
| Mano | oculta para la IA | Gold, Ruby, Influence, Shortsword, Elven Curse |
| En juego | Man-at-Arms (guardia, def 4), Orc Grunt (guardia, def 3), Tithe Priest (def 3), los tres preparados | nada |

Si la IA juega todo: Gold 1 G, Ruby 2 G, Influence 3 G, Shortsword 2 C, Elven Curse 6 C: total 6 G y 8 C. Elven Curse no tiene aliado (no hay otra carta Wild de la IA en juego).

Variantes: **S9-E** (mano de la IA: Gold, Gold, Ruby, Influence, Shortsword: total 7 G y 2 C), **S9-G** (mano de la IA: Gold, Ruby, Influence, Street Thug, Elven Curse: 6 G y 6 C de las cartas, más el gasto de Street Thug, +1 G o +2 C), **S9-DT** (mano de la IA: Death Touch, Ruby, Influence, Shortsword, Elven Curse: 5 G y 12 C, con el aliado de Death Touch que se habilita al entrar Influence; CA-616).
