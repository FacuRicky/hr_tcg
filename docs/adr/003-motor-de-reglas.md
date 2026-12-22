# ADR 003 - Diseño del motor de reglas

- Estado: propuesto (parte 1 de N). Lo aprueba el humano al mergear.
- Tarea: T-037. Autor: agente Arquitecto.
- Fuentes: `docs/negocio/reglas-del-juego.md`, `docs/02-diseno-solucion.md` (secciones 3 y 7), `docs/adr/001-stack-y-arquitectura.md` (secciones 3.3 y 3.7), `docs/negocio/criterios/` (CA citados en cada ficha).

## 1. Contexto y alcance

El humano pidió un documento técnico que diga qué programar en cada mecánica del juego, con su definición de "hecho", y que divida el trabajo en tareas chicas (por ejemplo: programar los puntos de vida, programar los puntos de ataque, probar que la vida baja tras un ataque).

Este ADR se escribe por partes:

| Parte | Contenido | Estado |
|---|---|---|
| 1 (este documento) | Diseño técnico común del motor y bloque 1: recursos, vida, derrota, preparación, comienzo de turno, fases de descarte y de robo, fin de partida | Propuesta |
| 2 | Cartas y habilidades: jugar carta, efecto principal, gasto, aliado, sacrificio, elecciones, "Jugar todas", recálculo | Pendiente |
| 3 | Combate: ataques, aturdir, guardias, objetivos, multiplicador aplicado al combate | Pendiente |
| 4 | Mercado: fila, compras, gemas de fuego, modificador de compra, mercado agotado | Pendiente |
| 5 | Registro del turno, deshacer y puntos sin retorno | Pendiente |

Alcance de la parte 1:

- Escribo solo este archivo. No cambio `contract/`, `docs/02-diseno-solucion.md` ni `docs/03-tareas.md`.
- La sección 2 vale para todas las partes. Las partes siguientes agregan fichas, no cambian la sección 2 sin una enmienda.
- Criterio de éxito: cada mecánica del bloque 1 tiene una ficha con estado, operaciones, reglas, CA y "Hecho cuando", y una subtarea asignada.
- Supuestos: los CA de `docs/negocio/criterios/` están aprobados (T-005); el reglamento de T-036 está aprobado; el estado interno del motor no es parte del contrato (el contrato describe vistas y mensajes).
- Vuelta atrás: es un documento nuevo; se revierte quitando el archivo en un PR.

## 2. Diseño técnico del motor

### 2.1 Principios

| Principio | Cómo se cumple |
|---|---|
| Sin Godot (ADR 001, regla 1) | Todo en `backend/Rules/`, proyecto sin referencias externas salvo la librería estándar. |
| Determinismo (RNF-04) | Sin `System.Random`, `Random.Shared`, `Guid.NewGuid`, `DateTime.*` ni `Environment.TickCount`. Sin aritmética de coma flotante. Sin depender del orden de iteración de `Dictionary` o `HashSet`: las colecciones que se recorren son `List<T>` o están ordenadas por clave. |
| Estado serializable (regla 5) | Todo el estado es datos: clases con propiedades públicas, sin delegados ni referencias circulares. Se guarda y restaura con `System.Text.Json`. |
| Servidor autoritativo (regla 2) | El motor calcula las jugadas válidas; el servidor las envía al cliente. El cliente nunca deduce reglas. |
| Información oculta (sección 3.7) | El motor tiene el estado completo; el filtrado por jugador lo hace `backend/Server/`. En la copia local de la partida libre, una carta del rival que no se ve es una instancia sin definición (`DefinitionId = null`). |
| N jugadores | Jugadores en una lista ordenada por asiento y agrupados en equipos. Nada asume exactamente 2. El MVP usa 2 jugadores en 2 equipos. |

### 2.2 Estado de partida

Las zonas guardan identificadores de instancia (`int`), no objetos. Las instancias viven en un solo diccionario de la partida. El índice 0 de `Deck` es la carta de arriba.

| Tipo | Campos | Notas |
|---|---|---|
| `MatchState` | `SchemaVersion`, `Config`, `Players` (`List<PlayerState>`), `Instances` (`SortedDictionary<int, CardInstance>`), `NextInstanceId`, `TurnNumber`, `ActiveSeat`, `Phase`, `PendingChoice`, `DamageMultiplier`, `MarketExhaustedOnTurn` (`int?`), `Market`, `Rng` (`RngState`), `Outcome` (`MatchOutcome?`) | Raíz. `TurnNumber` empieza en 0 antes del turno 1. `DamageMultiplier` vale 1, 2 o 3. |
| `MatchConfig` | `TurnLimit` (o libre: lo usa el servidor), `MarketRowSize`, `FatigueStartTurn` (40), `FatigueDamage` (1), `CardDataVersion`, `Seats` (`List<SeatConfig>`) | Pública e inmutable durante la partida (ADR 001, 3.8). |
| `SeatConfig` | `PlayerId` (UUID como texto, lo da el servidor), `TeamId`, `StartingDeck` (`List<string>` de identificadores de carta), `StartingHealth`, `Powers` (vacía en el MVP), `OpeningHandSize` | El MVP pone 3 en el primer asiento y 5 en el segundo después del sorteo. |
| `PlayerState` | `Seat`, `PlayerId`, `TeamId`, `Health`, `MaxHealth`, `Deck`, `Hand`, `InPlay`, `Discard` (`List<int>`), `Gold`, `Combat`, `PendingDiscards`, `Eliminated` | `MaxHealth` es la vida inicial (tope de DR-02). Las partes 2 a 4 agregan aliados usados y modificador de compra. |
| `CardInstance` | `InstanceId`, `DefinitionId` (`string?`), `OwnerSeat`, `Ready`, `DamageThisTurn` | `Ready` y `DamageThisTurn` solo tienen sentido en campeones (parte 3). |
| `MarketState` | `Deck`, `Row` (`List<int?>`, con huecos), `FireGems` (cantidad), `SacrificePile` | Se llena en la parte 4. |
| `Phase` (enum) | `Setup`, `TurnStart`, `PendingDiscards`, `Main`, `Ended` | Descarte y robo ocurren dentro de una sola operación (`EndTurn`), así que no son fases observables. |
| `PendingChoice` | `Seat`, `Kind`, `Options` (`List<int>`), `Min`, `Max` | En el bloque 1 solo existe `Kind = Discard`. La parte 2 agrega los demás. |
| `MatchOutcome` | `Reason` (`HealthZero`, `Concession`, `Abandonment`, `TimeLimit48h`), `WinningTeams` (`List<int>`, vacía en empate), `EndedOnTurn` | Lista cerrada de RF-30. |

### 2.3 Azar con semilla

- Generador propio en `backend/Rules/Random/`: **xoshiro256\*\*** con estado de 4 `ulong`, sembrado con SplitMix64. Se implementa en el proyecto (unas 30 líneas) para que la secuencia no dependa de la versión de .NET y su estado se pueda serializar.
- `RngState` guarda un generador por flujo: `Match` (sorteo y efectos de azar sin dueño), `Market` (barajar el mercado) y uno por asiento (`Seat:N`, barajar su mazo). Así se cumple el ADR 002: en la partida libre cada PC conoce su flujo y el del mercado, no el del rival.
- Firma: `ulong NextUInt64(RngStream stream)`; `int NextInt(RngStream stream, int exclusiveMax)` sin sesgo (rechazo); `void Shuffle(List<int> cards, RngStream stream)` con Fisher-Yates de atrás hacia adelante.
- Las semillas entran por `MatchSetup` (sección 2.5). Las genera `backend/Server/` con un generador criptográfico, nunca el motor.

### 2.4 Jugadas y flujo

Jugada (intención) del bloque 1:

| Jugada | Campos | Válida cuando |
|---|---|---|
| `EndTurnIntent` | `Seat`, `Confirmed` | Asiento activo, fase `Main`, sin elección pendiente, mano vacía (RF-24b). Con `Confirmed = false` y algo pendiente, el motor devuelve el aviso de RF-24 en vez de terminar (D-69); el contenido del aviso se completa en las partes 2 a 4. |
| `ChooseDiscardsIntent` | `Seat`, `InstanceIds` | Fase `PendingDiscards`, asiento activo, exactamente `min(PendingDiscards, mano)` cartas distintas de su mano. |

Operaciones del motor que no son jugadas, porque las dispara el servidor (D-69):

| Operación | Para qué |
|---|---|
| `Concede(state, seat)` | Rendirse en cualquier momento (RF-06, DR-08). |
| `ForfeitTurn(state)` | Tiempo agotado o desconexión (RF-08): fase de descarte y de robo sin resolver lo pendiente. |
| `EndByServer(state, reason, winningTeams)` | Abandono (RF-05) y límite de 48 horas (RF-09). El motor no tiene relojes: el servidor decide cuándo. |

Flujo, igual para toda jugada de todas las partes:

```csharp
IReadOnlyList<Intent> LegalIntents(MatchState s, int seat);
Rejection? Validate(MatchState s, Intent i);
ApplyResult Apply(MatchState s, Intent i);
// ApplyResult(MatchState State, IReadOnlyList<GameEvent> Events, Rejection? Rejected)
```

1. `Apply` llama primero a `Validate`. La validación solo lee el estado.
2. Si hay rechazo, devuelve el **mismo** objeto de estado, sin eventos, con el `Rejection` (código y detalle). El estado no cambia porque no se tocó (CL-11).
3. Si es válida, clona el estado (`MatchState.DeepClone()`), aplica la jugada sobre la copia y devuelve la copia con sus eventos, en orden. Si durante la aplicación salta una excepción de invariante, se descarta la copia y se informa como error interno: el estado anterior sigue intacto.
4. Después de cada operación que baja vida se comprueba la derrota (ficha F4). Si la partida terminó, se dejan de resolver efectos y `Phase = Ended`.
5. Con `Phase = Ended`, toda jugada se rechaza (CA-405).

Los códigos de `Rejection` son los de la lista cerrada del contrato (`contract/README.md`, sección 6). Si el motor necesita uno que no está, se agrega primero al contrato.

`GameEvent`: `Sequence`, `TurnNumber`, `Seat`, `Kind`, `PointOfNoReturn` y datos propios del tipo. Tipos del bloque 1: `TurnStarted`, `MultiplierChanged`, `FatigueDamage`, `HealthChanged`, `GoldChanged`, `CombatChanged`, `DiscardsPending`, `CardsDiscarded`, `DeckReshuffled`, `CardsDrawn`, `ChampionsReadied`, `TurnEnded`, `MatchEnded`. `CardsDrawn` lleva los identificadores; el servidor deja solo la cantidad en la vista del rival. La traducción a los eventos del contrato la hace `backend/Protocol/`.

### 2.5 Creación y serialización

- `MatchState RulesEngine.CreateMatch(MatchSetup setup, ICardCatalog catalog)`. `MatchSetup` trae `MatchConfig` y las semillas por flujo.
- `ICardCatalog`: `CardDefinition Get(string id)`. En el bloque 1 basta con las 4 cartas del mazo inicial; el catálogo completo llega con T-012 y la parte 2.
- `string MatchStateJson.Serialize(MatchState s)` y `MatchState Deserialize(string json)`: JSON con propiedades en orden fijo y sin espacios. Guardar, restaurar y volver a guardar da el mismo texto.
- `string StateHash(MatchState s)`: SHA-256 del JSON. Lo usan los tests de determinismo; la huella pública de la partida libre (ADR 002) usa la proyección pública, no esta.

### 2.6 Operaciones internas compartidas

Primitivas que usan todas las partes. Son `internal` y los tests las ven con `InternalsVisibleTo`.

| Primitiva | Efecto |
|---|---|
| `GainGold(p, n)`, `GainCombat(p, n)` | Suma `n ≥ 0` a la reserva. |
| `SpendGold(p, n)`, `SpendCombat(p, n)` | Resta; falla la validación si no alcanza. |
| `GainHealth(p, n)` | `Health = min(Health + n, MaxHealth)`. |
| `DealDamage(p, n, source)` | `Health -= n × DamageMultiplier`; después `CheckDefeat`. |
| `Draw(p, n)` | Roba de a una con rebarajado (F5). |
| `MoveCard(id, from, to)` | Mueve una instancia entre zonas; falla si no está en `from`. |
| `CheckDefeat()` | Marca eliminados y, si queda un solo equipo con jugadores vivos, termina la partida. |

## 3. Fichas del bloque 1

En orden de programación. Comandos comunes de "Hecho cuando" (solución `backend/HeroRealms.slnx`):

- `dotnet build backend/HeroRealms.slnx -c Release` sin errores ni advertencias.
- `dotnet format backend/HeroRealms.slnx --verify-no-changes`.
- `dotnet test backend/HeroRealms.slnx -c Release --filter "Ficha=FN"` en verde, con los tests marcados `[Trait("Ficha", "FN")]`.
- Los tests de aislamiento de T-010 siguen en verde.

Muchos CA usan cartas (Gold, Spark, Tithe Priest). En el bloque 1 los tests llegan al mismo estado con las primitivas; el CA completo, jugando las cartas, se vuelve a probar en la parte 2.

### F1. Estado, azar y serialización

- **Se programa:** los tipos de la sección 2.2, `DeepClone`, el generador de la sección 2.3, `Serialize`, `Deserialize` y `StateHash`.
- **Reglas:** RNF-04; ADR 001, reglas 1 y 5.
- **CA:** no hay CA de este nivel (CA-603 a CA-605 prueban el determinismo con partidas completas y llegan con el simulador). Casos propuestos:
  - Dado la semilla 1234, cuando se baraja dos veces una lista de 10 en partidas nuevas, entonces el orden es el mismo.
  - Dado un estado cualquiera, cuando se serializa, se restaura y se vuelve a serializar, entonces los dos textos son iguales.
  - Dado un estado, cuando se clona y se cambia la copia, entonces el original no cambia.
- **Hecho cuando:** los 3 casos pasan con `Ficha=F1`, y un test fija los 5 primeros `NextUInt64` de la semilla 1234 (para detectar cambios del algoritmo).

### F2. Recursos: oro y combate

- **Se programa:** `Gold` y `Combat` en `PlayerState`; `GainGold`, `GainCombat`, `SpendGold`, `SpendCombat`; eventos `GoldChanged` y `CombatChanged`; vuelta a 0 en la fase de descarte (F7).
- **Reglas:** DR-01.
- **CA:** CA-106 y CA-144 (contadores, con cartas: parte 2), CA-127 (se pierden al final del turno).
- **Caso propuesto (sin cartas):** Dado Ana con 0 G, cuando gana 1, 2 y 2 de oro, entonces su reserva es 5 G y hay 3 eventos `GoldChanged`. Dado 3 G, cuando intenta gastar 4, entonces se rechaza y la reserva sigue en 3.
- **Hecho cuando:** pasan los casos propuestos y el caso "reserva a 0 al terminar el turno" de F7.

### F3. Vida y tope

- **Se programa:** `Health`, `MaxHealth` (copia de `StartingHealth`), `GainHealth` con tope y evento `HealthChanged` con el valor anterior y el nuevo.
- **Reglas:** DR-02, D-05 (D1).
- **CA:** CA-401 (47 + 6 queda en 50), CA-402 (en 50, ganar 1 sigue en 50), CA-103 (empiezan con 50).
- **Hecho cuando:** CA-401 y CA-402 pasan con `GainHealth` directo (la versión con Taxation y Tithe Priest queda en la parte 2), y ganar 0 no emite evento.

### F4. Daño, derrota y fin de partida

- **Se programa:** `DealDamage` con `DamageMultiplier`; `CheckDefeat`; `MatchOutcome`; `Concede`; `EndByServer`; rechazo de toda jugada con `Phase = Ended`. En 1 contra 1 gana el equipo que queda; la regla para más de 2 equipos queda para la etapa de modos (hueco 6).
- **Reglas:** DR-03, DR-06 (solo la multiplicación del daño directo), DR-52, RF-06, RF-30.
- **CA:** CA-403 y CA-404 (vida a 0 y negativa; el ataque es de la parte 3, aquí con `DealDamage`), CA-405 (nada después del fin), CA-406 (derrota por fatiga), CA-021 y CA-022 (rendición, RF-06), CA-408 (lista cerrada de motivos).
- **Hecho cuando:** Bruno con 6 de vida y `DealDamage(6)` termina la partida con `HealthZero` y gana el equipo de Ana; con `DealDamage(9)` queda en −3 y pierde igual; con multiplicador 3, `DealDamage(2)` le quita 6; después del fin, `EndTurnIntent` se rechaza y `StateHash` no cambia.

### F5. Robo y rebarajado

- **Se programa:** `Draw(p, n)`: por cada carta, si el mazo está vacío y el descarte no, baraja el descarte con el flujo del asiento (evento `DeckReshuffled`, punto sin retorno) y sigue; si los dos están vacíos, para sin error. Las cartas en juego nunca entran. Cada robo emite `CardsDrawn` (punto sin retorno).
- **Reglas:** DR-21, DR-50 (robar y barajar son puntos sin retorno).
- **CA:** CA-128, CA-129 (2 del mazo, baraja 10, roba 3), CA-130 y CL-01 (mazo y descarte vacíos), CA-810 (baraja solo si hace falta), CA-811 (las cartas en juego no entran).
- **Hecho cuando:** pasan CA-128, CA-129, CA-130, CA-810 y CA-811, con el estado armado a mano en los tests (supuesto de T-005: el orden de los datos de ejemplo se construye directo).

### F6. Preparación de la partida

- **Se programa:** `CreateMatch`: crea un `PlayerState` por asiento con `Health = MaxHealth = StartingHealth`; crea las instancias del mazo inicial en el orden de la configuración; baraja cada mazo con su flujo; sortea el asiento inicial con el flujo `Match` y lo guarda en `ActiveSeat` (el orden de `Players` no cambia); el primero roba 3 y el segundo 5 (en N jugadores, el valor de `OpeningHandSize`); empieza el turno 1 (F8). La fila de mercado y las gemas se preparan en la parte 4 (CA-101, CA-102).
- **Reglas:** RF-11, RF-12, D-03, D-15.
- **CA:** CA-103 (10 cartas: 7 Gold, 1 Ruby, 1 Dagger, 1 Shortsword; 50 de vida), CA-104 (3 y 5 cartas; misma semilla, mismo sorteo).
- **Hecho cuando:** pasan CA-103 y CA-104 (CA-104 con la semilla que da la mano de S0, o con la comprobación de cantidades y de repetibilidad si la semilla no se busca), y una configuración con 3 asientos crea 3 jugadores sin error.

### F7. Fin del turno: fase de descarte y fase de robo

- **Se programa:** `EndTurnIntent` y `ForfeitTurn`. Fase de descarte: `Gold = Combat = 0`; acciones y objetos en juego al descarte; cartas de la mano al descarte (solo pasa con `ForfeitTurn`, porque `EndTurnIntent` exige la mano vacía); campeones propios `Ready = true` y `DamageThisTurn = 0` en todos los campeones. Fase de robo: `Draw(p, 5)`. Después pasa el turno al siguiente asiento con vida (F8). `ForfeitTurn` además anula la elección pendiente y los descartes pendientes del jugador activo.
- **Reglas:** DR-20, DR-01, DR-52, RF-08, RF-24b, RF-25, D-42.
- **CA:** CA-127 (fase de descarte), CA-128 (robo y pase de turno), CA-135 (no se termina con cartas en la mano), CA-806 (tiempo agotado con descartes pendientes: mano al descarte, robo con rebarajado, descartes anulados), CA-142 (sin aviso si no queda nada).
- **Hecho cuando:** pasan CA-127, CA-128 y CA-806 con primitivas; `EndTurnIntent` con cartas en la mano se rechaza sin cambiar `StateHash`; `EndTurnIntent` de un asiento no activo se rechaza (CA-134).

### F8. Comienzo del turno

- **Se programa:** `BeginTurn`, que corre al final de F7 y de F6, en el orden de DR-07: 1) `TurnNumber++`, `ActiveSeat` y, si `MarketExhaustedOnTurn < TurnNumber` y el multiplicador es 2, pasa a 3; 2) si `TurnNumber ≥ FatigueStartTurn`, `DealDamage(activo, FatigueDamage)`; 3) `CheckDefeat` y, si terminó, para; 4) si `PendingDiscards > 0` y hay cartas en la mano, `Phase = PendingDiscards` con `PendingChoice` de `min(pendientes, mano)` cartas; si la mano está vacía, se anulan; 5) `Phase = Main`. `ChooseDiscardsIntent` mueve las cartas al descarte, pone `PendingDiscards = 0` y pasa a `Main`. Solo el asiento activo tiene jugadas legales (DR-08).
- **Reglas:** DR-07, DR-04, DR-05 (paso de x2 a x3), DR-03, DR-08, RF-26, D-41.
- **CA:** CA-407 (fatiga desde el 40, siempre 1), CA-406 y CA-813 (derrota por fatiga sin pedir descartes), CA-805 (turno perdido cuenta; x3 y fatiga de 3), CA-807 (orden completo), CA-131 y CA-132 (descartes al comienzo del turno propio), CA-133 (mano vacía), CA-134 y CA-023 (solo actúa el activo).
- **Hecho cuando:** pasan todos esos CA con primitivas (los descartes pendientes se cargan directo; Spark y Elven Curse son de la parte 2); con `PendingChoice` abierta, `EndTurnIntent` se rechaza; un turno perdido con `ForfeitTurn` suma 1 a `TurnNumber`.

### Cierre del bloque 1

El bloque está hecho cuando las 8 fichas están en verde, `dotnet test backend/HeroRealms.slnx -c Release` pasa completo, y un test de humo juega 60 turnos solo con `EndTurnIntent` y `ChooseDiscardsIntent` (cartas del mazo inicial movidas con primitivas) hasta que la fatiga termina la partida, dos veces con la misma semilla y el mismo `StateHash` final.

## 4. División en subtareas

Cada ficha tiene una subtarea de Backend (programar) y una de Tests (probar). Tests escribe desde los CA y este ADR, sin mirar la implementación, en paralelo; su subtarea termina cuando la de Backend está hecha y los tests pasan. Un test que falla por un bug se reporta, no se ajusta.

| ID | Ficha | Agente | Depende de | Entregable |
|---|---|---|---|---|
| T-013a | F1 Estado, azar y serialización | Backend | T-011 | `backend/Rules/State/`, `backend/Rules/Random/` |
| T-018a | Tests de F1 | Tests | T-013a | `backend/Tests/Rules/F1*` |
| T-013b | F2 Recursos | Backend | T-013a | `backend/Rules/` |
| T-018b | Tests de F2 | Tests | T-013b | `backend/Tests/Rules/F2*` |
| T-013c | F3 Vida y tope | Backend | T-013a | `backend/Rules/` |
| T-018c | Tests de F3 | Tests | T-013c | `backend/Tests/Rules/F3*` |
| T-013d | F4 Daño, derrota y fin de partida | Backend | T-013c | `backend/Rules/` |
| T-018d | Tests de F4 | Tests | T-013d | `backend/Tests/Rules/F4*` |
| T-013e | F5 Robo y rebarajado | Backend | T-013a | `backend/Rules/` |
| T-018e | Tests de F5 | Tests | T-013e | `backend/Tests/Rules/F5*` |
| T-013f | F6 Preparación (con catálogo mínimo de 4 cartas) | Backend | T-013e | `backend/Rules/`, JSON de las 4 cartas iniciales |
| T-018f | Tests de F6 | Tests | T-013f | `backend/Tests/Rules/F6*` |
| T-013g | F7 Fin del turno: descarte y robo | Backend | T-013b, T-013e | `backend/Rules/` |
| T-018g | Tests de F7 | Tests | T-013g | `backend/Tests/Rules/F7*` |
| T-013h | F8 Comienzo del turno y cierre del bloque | Backend | T-013d, T-013f, T-013g | `backend/Rules/` |
| T-018h | Tests de F8 y test de humo del bloque | Tests | T-013h | `backend/Tests/Rules/F8*` |

T-013b, T-013c y T-013e pueden ir en paralelo después de T-013a solo si tocan archivos distintos; si no, en ese orden. Cada par T-013x y T-018x es un PR por capa (ramas `-backend` y `-tests`).

`@sesion: reemplazar T-013 por estas subtareas en docs/03-tareas.md (T-013a a T-013h y T-018a a T-018h), mover DR-02 a DR-04, DR-07 y el fin de partida de T-016 a este bloque, y decidir la dependencia con T-012 (hueco 1).`

## 5. Huecos para el humano

No agregué reglas. Son puntos que encontré al cruzar los documentos:

1. **Orden T-012 y T-013.** `03-tareas.md` pone el modelo de cartas (T-012) antes del estado (T-013), pero el modelo de habilidades es la parte 2 de este ADR. Propuesta: T-013a a T-013h dependen de T-011 y usan un catálogo mínimo de las 4 cartas iniciales; T-012 pasa después de este bloque. Decide el humano.
2. **Trazabilidad desactualizada.** `docs/negocio/criterios/trazabilidad.md`, sección 2, no tiene filas para DR-07 ni DR-08 (son posteriores). Sus CA existen: DR-07 en CA-805, CA-806, CA-807, CA-813; DR-08 en CA-131, CA-134, CA-022. Petición a @negocio.
3. **Menos cartas en la mano que descartes pendientes.** CA-133 cubre la mano vacía, pero ningún CA dice qué pasa con 1 carta y 2 descartes. F8 asume `min(pendientes, mano)` y anula el resto. Caso a confirmar: Dado Bruno con 1 carta y 2 descartes pendientes, cuando empieza su turno, entonces descarta esa carta y el otro descarte se anula.
4. **Descarte inválido.** No hay CA para un `ChooseDiscardsIntent` con cartas que no están en la mano o con otra cantidad. Caso propuesto: Dado 2 descartes pendientes, cuando Bruno elige 1 carta o una carta de su descarte, entonces se rechaza y el estado no cambia.
5. **Borrado del daño de los campeones.** El reglamento (3.3, paso 4) lo pone en la fase de descarte; DR-20 no lo nombra y está en DR-31. F7 lo aplica a todos los campeones al final del turno. Conviene que DR-20 lo diga (@arquitecto en la próxima versión del diseño, sin cambio de comportamiento).
6. **Derrota con más de 2 equipos.** DR-03 y RF-30 están escritos para 1 contra 1. El modelo admite N jugadores, pero quién gana cuando cae un jugador de un equipo (2 contra 2 con vida compartida, jefe) queda para el diseño de esos modos.
7. **Frase del tope de vida.** DR-02 dice que en el turno propio la vida solo sube, pero la fatiga la baja al comienzo del turno propio. El resultado no cambia; ya está anotado en el reglamento (sección 11, punto 5).
8. **Eventos del contrato.** No leí los esquemas de eventos de `contract/` (fuera de lo pedido). Hay que comprobar que existen eventos para fatiga, cambio de multiplicador y rebarajado; si faltan, se agregan al contrato antes de T-013h.
9. **Reglas sin CA directo.** DR-01 y DR-02 solo tienen CA con cartas de la parte 2, y el determinismo de RNF-04 solo con partidas completas. Los casos propuestos de F1, F2 y F3 necesitan el visto bueno de Negocio para pasar a `docs/negocio/criterios/`.
