# Contrato v1

Estado: v1.1.0 (T-007b: reproducción de turnos en la partida libre, D-70 y D-73). Base: v1.0.0 de T-007. Cierra DA-05 del ADR 001. Dueño: agente Arquitecto. Backend y Frontend implementan contra este contrato y no lo modifican; si necesitan un cambio, lo piden por escrito (`@arquitecto: petición` en `docs/03-tareas.md`).

Fuentes: `docs/02-diseno-solucion.md` (secciones 7 y 8), `docs/adr/001-stack-y-arquitectura.md` y `docs/adr/002-sincronizacion-partida-libre.md`.

## 1. Qué cubre

- Mensajes entre cliente y servidor de partida (`c2s.*` y `s2c.*`), en red (invitado, ENet con DTLS) y en memoria (anfitrión, partida contra la IA, partida libre local).
- Mensajes entre los dos juegos de una partida libre (`p2p.*`).
- Vista de jugador, eventos, elecciones y jugadas válidas.
- Configuración de partida, código de invitación y resultado de partida para el historial.
- Proyección pública del estado y su huella (partida libre).
- Esquema de los JSON de cartas, incluidas la marca oculta "orden importa" y las cartas solo de prueba.

## 2. Formato elegido

**JSON Schema 2020-12**, un archivo por grupo de mensajes o por documento, con tipos comunes reutilizados por `$ref`, y ejemplos JSON que el CI valida contra los esquemas (D-64).

Motivos:

- Los mensajes ya son DTOs serializados a JSON (ADR 001, regla 3). JSON Schema describe exactamente eso, sin una capa de traducción.
- Es un estándar con validadores maduros por línea de comandos (Node y Python) y bibliotecas para .NET, así que el mismo esquema sirve para `contract-lint` y para los tests de ida y vuelta de `backend/Tests/`.
- Expresa lo que el contrato necesita: listas cerradas (`enum`, `const`), uniones discriminadas (`oneOf` con `kind` u `op`), objetos cerrados (`additionalProperties` y `unevaluatedProperties`) y condiciones simples (`if`/`then`).
- Los JSON de cartas usan el mismo formato, así que se validan con la misma herramienta.

Opciones descartadas:

| Opción | Por qué no |
|---|---|
| AsyncAPI 3 | Describe canales y servidores de brokers o WebSocket. Aquí hay un solo canal ENet con RPC de Godot y mensajes en memoria: AsyncAPI agregaría un documento envolvente sin validar nada más, porque sus cargas útiles igual son JSON Schema. |
| Protocol Buffers u otro formato binario | Exige generar código y cambia la serialización JSON que fija el ADR 001. El volumen de mensajes de un juego por turnos no lo justifica. |
| Solo documentación en Markdown | No se puede validar en CI. |

**Dialecto sin `$schema`.** Los archivos no llevan la palabra clave `$schema`: la herramienta de escritura del agente bloquea archivos que apunten a un esquema remoto. El dialecto es 2020-12 en todos los archivos y lo fija el validador (sección 13). Si el humano lo prefiere, se puede agregar `"$schema": "https://json-schema.org/draft/2020-12/schema"` a cada archivo sin cambiar nada más (decisión abierta DA-12 del ADR 001).

## 3. Archivos

| Archivo | Contenido |
|---|---|
| `schemas/common.schema.json` | Tipos comunes: UUID, fechas, huellas, secretos, asientos, identificadores de carta e instancia, sobre de mensaje, errores. |
| `schemas/config.schema.json` | Configuración de partida. |
| `schemas/cards.schema.json` | Archivo de datos de cartas, definición completa y pública, habilidades, efectos y selectores. |
| `schemas/events.schema.json` | Eventos del registro del turno. |
| `schemas/view.schema.json` | Vista de jugador, elecciones, jugadas válidas, avisos, temporizador, pausa. |
| `schemas/public-projection.schema.json` | Proyección pública del estado (huella de la partida libre). |
| `schemas/result.schema.json` | Resultado de partida para el historial. |
| `schemas/invitation.schema.json` | Contenido del código de invitación. |
| `schemas/c2s.schema.json` | Mensajes cliente → servidor. |
| `schemas/s2c.schema.json` | Mensajes servidor → cliente. |
| `schemas/p2p.schema.json` | Mensajes juego ↔ juego de la partida libre. |
| `schemas/message.schema.json` | Raíz: cualquier mensaje de los tres grupos. |
| `examples/messages/*.json` | Un ejemplo por mensaje principal; se validan contra `message.schema.json`. |
| `examples/cards/*.json` | Cartas del set base y cartas de prueba; se validan contra `cards.schema.json`. |
| `examples/config/*.json` | Configuración con tiempo y libre; contra `config.schema.json`. |
| `examples/invitation/*.json` | Invitación decodificada; contra `invitation.schema.json`. |
| `examples/result/*.json` | Resultados; contra `result.schema.json`. |
| `examples/invalid/messages/*.json` | Mensajes que **deben fallar** contra `message.schema.json`: una definición pública con `orderMatters`, una vista con un campo extra y una reproducción de turnos de más de una ronda (sección 13). |
| `examples/invalid/cards/*.json` | Archivo de cartas que **debe fallar** contra `cards.schema.json`: una carta `test-` en un archivo con `testOnly: false`. |

Los `$id` usan la base `https://github.com/FacuRicky/hr_tcg/contract/v1/`. Es solo un identificador: nada se descarga de esa dirección, y los `$ref` relativos se resuelven entre los archivos locales.

Los ejemplos usan datos de `docs/negocio/criterios/00-datos-de-ejemplo.md` (S0, S1, S8). Los identificadores de instancia (`c001`, `m041`...) son ilustrativos. La lista `cards` de `s2c-match-started.json` está abreviada: en una partida real trae todas las definiciones que usa la partida.

## 4. Sobre común y convenciones

Todo mensaje tiene este sobre (`common.schema.json#/$defs/envelope`):

| Campo | Tipo | Uso |
|---|---|---|
| `protocolVersion` | entero, `1` | Versión mayor del protocolo. |
| `type` | texto | Identificador único de la operación: `c2s.<nombre>`, `s2c.<nombre>` o `p2p.<nombre>`. |
| `messageId` | UUID | Lo genera quien envía, en `backend/Server/` o en el adaptador, nunca en `backend/Rules/`. |
| `correlationId` | UUID, opcional | `messageId` del mensaje que provocó este. Obligatorio en las respuestas marcadas en la sección 5. En `s2c.update` va el de la jugada que lo provocó; falta cuando lo provoca el servidor (comienzo de turno, tiempo agotado). |
| `payload` | objeto | Contenido propio del mensaje. |

Convenciones:

- **Identificadores del contrato en inglés** (`camelCase` para campos, valores de `enum` y nombres de operación; `kebab-case` para códigos de error e identificadores de carta), sin tildes. Los textos que ve el jugador están en español y salen de los datos de cartas o del cliente (D-66, RNF-07).
- UTF-8. Objetos cerrados: un campo desconocido invalida el mensaje (`malformed-message`).
- Los campos opcionales se omiten; los que el esquema declara como "objeto o `null`" van siempre, con `null` cuando no aplican.
- Fechas en UTC con sufijo `Z` (RFC 3339). Duraciones en milisegundos. El estado del motor no contiene relojes (ADR 001, sección 5): las fechas y los tiempos restantes los agrega `backend/Server/`.
- Las listas siguen el orden del juego: la mano en su orden, el descarte de la más antigua a la más reciente, las cartas en juego por orden de entrada, la fila de izquierda a derecha, los jugadores por asiento.

## 5. Operaciones

### 5.1 Cliente → servidor

| Operación | Para qué | Respuesta | Requisitos |
|---|---|---|---|
| `c2s.join` | Unirse con el token de la invitación. Primer mensaje; plazo de 10 s (D-68). | `s2c.joinAccepted` y, con los dos jugadores, `s2c.matchStarted`; o `s2c.joinRejected` y cierre. | RF-02, RF-03, RNF-03 |
| `c2s.rejoin` | Volver a unirse con la credencial de reconexión. | `s2c.joinAccepted` (`reconnected` true) y `s2c.matchStarted` (`reconnected` true); o `s2c.joinRejected`. | RF-05b, D-54 |
| `c2s.action` | Una jugada (sección 5.2). | `s2c.update` a los dos, o al que la envió `s2c.actionRejected`, `s2c.endTurnWarning`, `s2c.playAllStopped` o `s2c.choiceRequested`. Deshacer responde `s2c.undone`. | RF-20 a RF-28 |
| `c2s.surrender` | Rendirse en cualquier momento. No es una jugada. | `s2c.matchEnded` a los dos. | RF-06 |
| `c2s.pauseDecision` | Finalizar partida o Esperar durante la pausa. | `s2c.matchEnded` (`endMatch`) o nada (`wait`). | RF-05 |

### 5.2 Jugadas (`c2s.action`, campo `action.kind`)

| `kind` | Para qué | Requisitos |
|---|---|---|
| `playCard` | Jugar una carta de la mano. | DR-10, DR-17 |
| `playAll` | Jugar todas las cartas en el orden de la mano. La resuelve el servidor; cada carta jugada es una acción que se deshace por separado. | RF-24b, RF-24c, D-34, D-56 |
| `useExpend` | Usar el gasto de un campeón propio preparado. | RF-22, DR-11 |
| `useSelfSacrifice` | Autosacrificio de una carta propia en juego. | RF-22, DR-13 |
| `buy` con `source: row` | Comprar una carta de la fila. | DR-22, DR-50 |
| `buy` con `source: fireGems` | Comprar una gema de fuego. | DR-24, DR-51 |
| `attack` | Gastar combate contra el rival o un campeón rival. | DR-30 a DR-36 |
| `choose` | Resolver la elección pendiente. | RF-23, DR-18 |
| `discardForced` | Confirmar los descartes forzados al comienzo del turno. | RF-26, DR-07 |
| `undo` | Deshacer la última acción del turno. | RF-28, DR-50 a DR-53 |
| `endTurn` | Terminar el turno; `confirmWarnings` confirma el aviso. | RF-24, RF-25 |

### 5.3 Servidor → cliente

| Operación | Para qué | Requisitos |
|---|---|---|
| `s2c.joinAccepted` | Unión aceptada: asiento, credencial de reconexión, jugadores. | RF-02, RF-03, D-54 |
| `s2c.joinRejected` | Unión rechazada, con un error de la sección 6. `correlationId` obligatorio salvo con `join-timeout` y `malformed-message`. | RF-02, CL-12 |
| `s2c.matchStarted` | Partida iniciada o retomada: configuración, quién empieza, definiciones públicas de cartas, vista. | RF-03, RF-10 a RF-12 |
| `s2c.update` | Eventos y vista nueva, a los dos jugadores. | RF-21, RF-27 |
| `s2c.actionRejected` | Jugada rechazada; el estado no cambió. | CL-11 |
| `s2c.choiceRequested` | Elección pedida, con las opciones válidas. | RF-23 |
| `s2c.playAllStopped` | Jugar todas cancelada o detenida, con las cartas a resaltar. | RF-24c |
| `s2c.endTurnWarning` | Aviso de fin de turno con lo pendiente. | RF-24, D-33 |
| `s2c.undone` | Acción deshecha: eventos que dejan de valer y vista nueva. | RF-28 |
| `s2c.turnLog` | Registro exacto del turno terminado. | RF-27, RF-27b |
| `s2c.opponentConnection` | El otro jugador se desconectó o volvió. | RF-05, RF-05b |
| `s2c.paused` | Pausa por desconexión con su cuenta atrás. | RF-05, D-23 |
| `s2c.resumed` | Fin de la pausa por reconexión. | RF-05b, D-47 |
| `s2c.matchEnded` | Partida terminada con el resultado. | RF-30, RF-31 |
| `s2c.matchAborted` | Partida terminada sin resultado (el anfitrión cerró). | CL-14, D-25 |

### 5.4 Juego ↔ juego (partida libre)

| Operación | Quién la envía | Para qué | Respuesta |
|---|---|---|---|
| `p2p.join` | Invitado | Unirse a la creación con el token. | `p2p.createOffer` o `p2p.joinRejected` |
| `p2p.joinRejected` | Creador | Unión o reconexión rechazada. `correlationId` obligatorio salvo con `join-timeout` y `malformed-message`. | — |
| `p2p.createOffer` | Creador | Configuración, fecha de creación, asientos, credencial de partida y compromiso de su aporte a la semilla. | `p2p.seedContribution` |
| `p2p.seedContribution` | Invitado | Aporte `b` a la semilla del mercado. | `p2p.seedReveal` |
| `p2p.seedReveal` | Creador | Revela el aporte `a`; semilla = SHA-256(`a` ‖ `b`). | `p2p.createConfirmed` o `p2p.error` |
| `p2p.createConfirmed` | Invitado | Huella del estado público inicial. | — (si no coincide, `p2p.error`) |
| `p2p.hello` | Los dos | Primer mensaje de cada sesión: estado de la copia, marcas de los últimos turnos (`lastTurns`) y pendientes. | `p2p.hello` del creador; después `p2p.catchUp` o `p2p.syncState` si hace falta (sección 10.6) |
| `p2p.turn` | El que jugó | Registro del turno con lo revelado y las huellas. | `p2p.turnAck` |
| `p2p.turnAck` | El que recibió | `applied`, `diverged`, `outOfTime` u `outOfOrder`, con el estado de su copia. Con `prevPublicHash` distinto del suyo: `diverged`, sin aplicar el turno (`previous-hash-mismatch`). Orden de las comprobaciones en la sección 10.4. | —, `p2p.catchUp` (`outOfOrder` con atraso de una ronda como mucho) o `p2p.syncState` |
| `p2p.catchUp` | La copia que va adelante | Reproducción de turnos: los registros que le faltan a la otra desde el último turno en común, como mucho una ronda (D-70). Hasta el acuse, quien lo envió no envía `p2p.turn`. | `p2p.catchUpAck` |
| `p2p.catchUpAck` | La copia que iba atrás | `applied`, `diverged` u `outOfTime`, hasta qué turno aplicó y el estado de su copia. Los turnos hasta `appliedThroughTurnNumber` quedan entregados. Con `diverged` gana la copia que envió los registros (D-73). | — o `p2p.syncState` |
| `p2p.surrender` | El que se rinde | Rendición, también como movimiento pendiente. | `p2p.surrenderAck` |
| `p2p.surrenderAck` | El otro | Rendición registrada. | — |
| `p2p.syncState` | La copia más nueva | Proyección pública completa para pisar la otra copia. | `p2p.syncAck` |
| `p2p.syncAck` | La copia que se pisó | `applied`, o `adjusted` con las cantidades del dueño (`ownerCounts`) y sus correcciones (`corrections`), que la ganadora aplica (sección 10.5). | — |
| `p2p.error` | Cualquiera | Error sin respuesta propia. | — |

## 6. Errores

Formato único (`common.schema.json#/$defs/problem`), inspirado en RFC 9457: `code` (lista cerrada), `title` y `detail` opcional, en español (D-65). No hay códigos HTTP. Si el código necesita un error nuevo, se agrega primero a esta tabla y a `errorCode`.

| Código | Título orientativo | Cuándo |
|---|---|---|
| `malformed-message` | El mensaje no es válido. | No cumple el esquema o el `type` no existe. |
| `protocol-version-mismatch` | Versión del juego incompatible. | `protocolVersion` distinto. |
| `card-data-mismatch` | Los datos de cartas no coinciden. | Versión o huella de los datos distinta al unirse o al crear una partida libre. |
| `not-joined` | Todavía no te uniste a la partida. | Jugada antes de la unión (CA-006). |
| `join-timeout` | Se agotó el tiempo para unirse. | El token no llegó en 10 s. |
| `invalid-token` | Código de invitación inválido. | Token inventado o de otra partida (CA-004). |
| `token-already-used` | El código de invitación ya se usó. | Segundo uso (CA-005). |
| `match-full` | La partida ya tiene todos sus jugadores. | Más conexiones que asientos. |
| `invalid-credential` | No se pudo volver a la partida. | Credencial de reconexión inválida o de una partida terminada. |
| `seat-already-connected` | Ese jugador ya está conectado. | El asiento tiene una conexión activa. |
| `match-not-in-progress` | La partida no está en curso. | Jugada antes de empezar o después de terminar. |
| `match-paused` | La partida está en pausa. | Jugada durante la pausa (RF-05). |
| `not-your-turn` | No es tu turno. | Jugada del jugador no activo (DR-08, CA-023). |
| `choice-pending` | Primero resuelve la elección pendiente. | Otra jugada con una elección pendiente (DR-18). |
| `forced-discards-pending` | Primero elige qué cartas descartar. | Otra jugada con descartes pendientes (DR-07). |
| `no-choice-pending` | No hay ninguna elección pendiente. | `choose` o `discardForced` sin elección, o con otro `choiceId`. |
| `invalid-choice` | Esa opción no es válida. | Opciones que no están en la elección o cantidad fuera de `min`/`max`. |
| `invalid-discard-selection` | Esas cartas no se pueden descartar. | Cantidad distinta de la pendiente o cartas que no están en la mano. |
| `card-not-in-hand` | Esa carta no está en tu mano. | `playCard` con una carta que no está en la mano. |
| `card-not-in-play` | Esa carta no está en juego. | Gasto o autosacrificio de una carta propia que no está en juego. |
| `hand-empty` | No tienes cartas en la mano. | `playAll` con la mano vacía. |
| `cards-in-hand` | Primero juega todas las cartas de tu mano. | `attack` o `endTurn` con cartas en la mano (DR-36, RF-24b, CL-28). |
| `no-expend-ability` | Esa carta no tiene gasto. | `useExpend` sobre una carta sin gasto. |
| `champion-exhausted` | Ese campeón ya está gastado. | `useExpend` sobre un campeón gastado. |
| `no-self-sacrifice-ability` | Esa carta no se puede sacrificar así. | `useSelfSacrifice` sobre una carta sin autosacrificio. |
| `card-not-in-market-row` | Esa carta no está en la fila. | Compra de una carta que no está en la fila. |
| `fire-gems-empty` | No quedan gemas de fuego. | Compra con la pila vacía (CL-03). |
| `insufficient-gold` | No te alcanza el oro. | Compra con oro insuficiente (CA-024). |
| `insufficient-combat` | No te alcanza el combate. | `attack` con más combate del que hay. |
| `invalid-amount` | Cantidad inválida. | Cantidad fuera de rango que pasa el esquema pero no la regla. |
| `invalid-target` | Ese objetivo no es válido. | Objetivo propio (DR-35), inexistente o que no es un campeón. |
| `target-protected-by-guard` | Hay un guardia que lo protege. | Ataque o efecto con objetivo bloqueado por un guardia preparado (DR-32). |
| `nothing-to-undo` | No hay nada que deshacer. | `undo` sin acciones desde el último punto sin retorno (DR-50). |
| `no-pause-in-progress` | La partida no está en pausa. | `c2s.pauseDecision` sin pausa, o del jugador desconectado. |
| `unknown-match` | No se conoce esa partida. | `p2p.*` con un `matchId` que no está en la lista de partidas en curso. |
| `invalid-match-credential` | No se pudo reconectar con la partida libre. | Credencial de partida inválida en `p2p.hello`. |
| `seed-commitment-mismatch` | La creación de la partida falló. | El aporte revelado no coincide con su compromiso, o la huella inicial no coincide. |
| `turn-out-of-order` | Turno fuera de orden. | `p2p.turn` que no es el siguiente esperado, o `p2p.catchUp` cuyo `from` no es el último turno de la copia del receptor o con registros no consecutivos. |
| `turn-out-of-time` | El turno llegó tarde. | `p2p.turn` entregado después de las 48 horas (D-48). |
| `previous-hash-mismatch` | Las copias de la partida no coinciden. | `prevPublicHash` de un `p2p.turn` distinto de la huella de la copia del receptor; el turno no se aplica (sección 10.4). También en `p2p.catchUp`: `from.publicHash` distinto de la huella del receptor o registros mal encadenados (el `prevPublicHash` de uno no es el `publicHash` del anterior); no se aplica ninguno (sección 10.6). |
| `illegal-turn` | El turno del rival no es válido en tu copia. | Un evento de `p2p.turn` o de un registro de `p2p.catchUp` no es legal con lo que sabe el receptor (ADR 002, sección 3.4). En la reproducción de un turno propio, también si una carta revelada no está en la zona privada que dice el registro (sección 10.6). |
| `internal-error` | Error interno. | Fallo inesperado. El estado no cambia. |

Ni `title` ni `detail` contienen tokens, credenciales, aportes a la semilla ni información oculta.

## 7. Código de invitación

- Contenido: `invitation.schema.json` (`v`, `mode`, `host`, `port`, `token`).
- Codificación: el prefijo `HR1.` seguido de la serialización RFC 8785 (JCS) del objeto, en UTF-8, codificada en base64url sin relleno. Ejemplo de contenido: `examples/invitation/con-tiempo.json`; el código resultante lo genera el test de ida y vuelta, no se escribe a mano.
- `host` es la dirección que el anfitrión escribe o pega al crear la partida: IPv4, IPv6 entre corchetes o un nombre de host como los de Tailscale (D-60). El juego no consulta servicios externos para obtenerla.
- `mode` le dice al invitado qué protocolo usar: `c2s.join` (con tiempo) o `p2p.join` (libre).
- En modo `--headless` hay un código por jugador, cada uno con su token (RF-04).
- El código contiene el token, así que es secreto: no se escribe en registros (RNF-03). DA-08 (validación del certificado DTLS) puede agregar un campo; sería `v: 2`.

## 8. Secretos y credenciales

Todos son valores de 256 bits en base64url (`secret256`), generados con un generador criptográfico en `backend/Server/`:

| Secreto | Vale para | Dónde se guarda |
|---|---|---|
| Token de invitación | Una unión, una vez. | Solo su huella en el servidor. |
| Credencial de reconexión | Esa partida y ese asiento, hasta que termina (D-54). | Huella en el servidor; valor en memoria del cliente. |
| Credencial de partida libre | Reconectar los dos juegos hasta que la partida libre termina. | En la copia local de los dos juegos. |
| Aportes a la semilla del mercado | Crear la semilla compartida (ADR 002, sección 3.2). | En la copia local, como parte del generador del mercado. |

Ninguno aparece en registros, títulos de error ni informes de diagnóstico.

## 9. Vistas e información oculta

El esquema cierra los objetos, pero no puede comprobar quién recibe qué. Estas reglas las comprueban los tests de `backend/Tests/` (ADR 001, sección 5):

- `players[i].hand` solo aparece en el elemento del que mira (`viewerSeat`). Para los demás, solo `handCount`.
- Ninguna vista lista el mazo de nadie ni el mazo de mercado: solo cantidades. La proyección pública sí lista el mazo de mercado, porque en la partida libre los dos lo conocen; nunca se envía como vista.
- `cardsDrawn.cards` solo va en la versión del dueño. El rival recibe `count`.
- `pendingChoice` y `validActions` solo traen datos del que mira.
- Ningún mensaje al cliente contiene la marca `orderMatters`: `s2c.matchStarted` usa `publicCardDefinition`. El cliente ve el resultado de la marca en `highlights.orderMatters` y en `s2c.playAllStopped`.
- Los identificadores de instancia no revelan el orden de los mazos y nunca se envían para cartas que el destinatario no puede ver.
- La vista del anfitrión es igual de filtrada que la del invitado (CA-027).

## 10. Flujos

### 10.1 Unión y comienzo

1. El invitado abre la conexión DTLS y envía `c2s.join` en menos de 10 s.
2. El servidor valida el token, la versión del protocolo y los datos de cartas, y responde `s2c.joinAccepted`.
3. Con los dos asientos ocupados, el servidor sortea quién empieza y envía `s2c.matchStarted` a cada uno, con su vista.

### 10.2 Jugada

1. El jugador activo envía `c2s.action`.
2. Si no es válida: `s2c.actionRejected` al que la envió, con el mismo `correlationId`; el estado no cambia.
3. Si pide elegir: `s2c.update` con lo resuelto hasta ese momento y `s2c.choiceRequested`. Solo valen `choose` y `c2s.surrender` hasta resolverla (DR-18).
4. Si se aplica: `s2c.update` a los dos jugadores, cada uno con su versión de los eventos y su vista.

**Jugar todas.** El servidor juega las cartas de a una, en el orden de la mano. Si hay en la mano una carta con la marca, no juega nada y responde `s2c.playAllStopped` con `outcome: cancelled`. Si entra una por un robo, se detiene y responde `outcome: stopped` con `playedCount`. Si una carta pide elegir entre varias opciones, envía `s2c.choiceRequested` y sigue después de `choose`. Cada carta jugada genera su `cardPlayed` con `viaPlayAll: true` y se deshace por separado (D-56).

**Fin de turno.** `endTurn` con `confirmWarnings: false` termina el turno si no hay nada que avisar; si hay, responde `s2c.endTurnWarning` y no termina. Con `confirmWarnings: true` termina siempre. La vista trae los mismos avisos en `endTurnWarnings`.

**Deshacer.** `undo` deshace la última acción hasta el último evento con `pointOfNoReturn: true` y responde `s2c.undone` a los dos jugadores con los `seq` que dejan de valer. `s2c.turnLog` nunca incluye eventos deshechos.

### 10.3 Desconexión (partida con tiempo)

1. Se corta la conexión de un jugador: `s2c.opponentConnection` (`connected: false`) al otro.
2. Si el turno del desconectado se agota: eventos `turnTimedOut` y siguientes en `s2c.update`, y `s2c.paused` con `decisionRemainingMs: 30000` y `pauseRemainingMs: 300000`.
3. El conectado responde `c2s.pauseDecision`. Sin respuesta en 30 s cuenta como `wait` (D-23) y el servidor reenvía `s2c.paused` con `decisionRemainingMs: 0`.
4. Si el desconectado vuelve con `c2s.rejoin`: `s2c.opponentConnection` (`connected: true`) y `s2c.resumed` con el turno del conectado y su límite completo.
5. Si el conectado elige `endMatch` o pasan los 5 minutos: `s2c.matchEnded` con `reason: opponentAbandoned`.

### 10.4 Partida libre

1. **Creación.** `p2p.join`, `p2p.createOffer`, `p2p.seedContribution`, `p2p.seedReveal` y `p2p.createConfirmed`. Los dos guardan la copia local con la configuración, la fecha de creación y el contenido completo de los datos de cartas (D-59).
2. **Cada sesión.** El invitado se conecta a la dirección guardada (que puede editar si cambió, D-60) y envía `p2p.hello` con la credencial de partida; el creador responde con su `p2p.hello`. Con los dos `hello`, los juegos comparan el último turno en común y, si una copia va atrás, se ponen al día con la reproducción de turnos (sección 10.6). Los turnos pendientes viajan así, en un `p2p.catchUp`.
3. **Turno con los dos conectados.** Al terminar un turno con el otro juego conectado, se envía con `p2p.turn`; el receptor responde `p2p.turnAck`. Si responde `outOfOrder`, el remitente compara el último turno en común con el `copy` del acuse y sigue con la sección 10.6. El receptor comprueba en este orden: 1) si ya aplicó ese `turnNumber`, repite su acuse; 2) si pasaron las 48 horas con su reloj, `outOfTime` (`turn-out-of-time`), sin aplicar; 3) si no es el turno siguiente, `outOfOrder` (`turn-out-of-order`), sin aplicar; 4) si `prevPublicHash` no es la huella de su copia, `diverged` (`previous-hash-mismatch`), sin aplicar; 5) si un evento no es legal en su copia, `diverged` (`illegal-turn`), sin aplicar; 6) lo aplica: `applied` si la huella coincide con `publicHash`, y si no, `diverged` sin error.
4. **Copias distintas: respaldo (D-57).** Si `turnAck.status` o `catchUpAck.status` es `diverged`, o si la comparación de la sección 10.6 no encuentra un último turno en común que coincida (huellas distintas o atraso mayor que una ronda), gana la copia más nueva: mayor `lastTurnNumber`; si empatan, `updatedAtUtc` más reciente; si también empatan, la del creador (D-67). Si el receptor no aplicó el turno (pasos 4 y 5), tiene un turno menos y gana la del remitente. Excepción: si el `diverged` viene de un `p2p.catchUpAck`, gana siempre la copia que envió los registros (D-73, sección 10.6). La ganadora envía `p2p.syncState` y la otra responde `p2p.syncAck` (sección 10.5). Los dos juegos agregan un evento `copiesDiverged` al registro para avisar. No hay bloqueo.
5. **Rendición (D-58).** `p2p.surrender` viaja como movimiento pendiente y cuenta como rendición aunque se entregue después de las 48 horas.
6. **48 horas.** El receptor decide si un turno llegó a tiempo con su reloj (`turn-out-of-time`, D-48).

### 10.5 Pisar una copia (D-57, D-67)

Regla: **la proyección ganadora manda solo en lo público común; la mano y el mazo de cada jugador (contenido, orden y cantidad) los decide siempre su dueño.** Nadie mueve cartas entre la mano y el mazo de otro.

Nombres: `G` es la copia ganadora, `R` la que recibe `p2p.syncState`, `S` el asiento de `R` y `P` la proyección recibida. Son **cartas propias** de `R` las instancias que en `R` están en la mano, el mazo, el descarte o en juego de `S`; son **privadas** las de la mano y el mazo de `S`. **Orden de recorrido** de las zonas públicas de `P`: por asiento, en juego y después descarte; luego la fila (de izquierda a derecha), el mazo de mercado (de arriba abajo) y la pila de sacrificio (de la más antigua a la más reciente).

El receptor `R`:

1. **Base.** Parte de su estado al final de su `lastTurnNumber`, el mismo momento que la huella (sección 12). Si estaba a mitad de un turno propio, ese turno se descarta y vuelve a empezar con DR-07 después de pisar; el generador propio vuelve a ese momento, así que los robos se repiten iguales. Durante el turno del rival no cambia la mano ni el mazo de `S` (DR-08; ninguna carta del set base lo hace, ADR 002, sección 1), así que su mano y su mazo valen aunque `R` tenga turnos de menos.
2. **Comprobación.** Si `P` no cumple el esquema o su `matchId` o su `config` no son los de `R`, responde `p2p.error` (`malformed-message`), no cambia nada y agrega `copiesDiverged` con `unresolved: true`.
3. **Lo público común.** Toma de `P`: `turnNumber`, `activeSeat`, `phase`, `damageMultiplier`, `marketExhaustedAtTurn`, el mercado completo (fila, mazo de mercado, gemas, sacrificio) y, de cada jugador, vida, en juego, descarte, oro, combate, descartes pendientes y modificador de compra.
4. **Lo privado.** La mano y el mazo de `S` quedan exactamente como estaban en `R`, y su `handCount` y `deckCount` son los de `R`, diga lo que diga `P`. Del rival, `R` solo tiene cartas ocultas sin identidad: toma de `P` su `handCount` y `deckCount` (el dueño de esas cantidades es `G`).
5. **Instancias de `P`.** Recorre las cartas de las zonas públicas de `P` en el orden de recorrido. Para cada una, en este orden de reglas:
   1. Si ya apareció antes en el recorrido: se quita (`duplicate`).
   2. Si es privada de `R`: se quita y sigue en la mano o el mazo de `S` (`inOwnerPrivateZone`).
   3. Si está en juego o en el descarte de `S` y no es una carta propia de `R`: se rechaza y se quita (`unknownInstance`). La carta no pasa a ninguna otra zona.
   4. Si no: queda donde dice `P`. También una carta propia de `R` que `P` pone en una zona pública del rival (por ejemplo, en juego del rival): se queda ahí y no cuenta como faltante en el paso 6.

   Quitar una carta de la fila deja el hueco en `null`; de cualquier otra zona, la saca de la lista sin cambiar el orden de las demás.
6. **Cartas propias que faltan.** Las cartas propias de `R` que en `R` estaban en una zona pública de `S` (en juego por orden de entrada y después el descarte en su orden) y que después del paso 5 no están en ninguna zona pública van **al final del descarte de `S`**, en ese orden, sin daño ni estado gastado (`missingFromProjection`). Motivo: la mano y el mazo no se tocan (lo privado lo decide su dueño y ninguna posición del mazo sería comprobable por el rival), el descarte es público y así las dos copias ven lo mismo, y la carta no se pierde.
7. **Respuesta.** Si los pasos 5 y 6 no produjeron correcciones y las cantidades de `S` en `P` eran las de `R`, responde `p2p.syncAck` con `status: applied`. Si no, `status: adjusted` con `ownerCounts` (las cantidades de `S` en `R`) y `corrections` en el orden en que se aplicaron. En los dos casos manda la huella nueva en `copy` y agrega `copiesDiverged` al registro, con `ownerCorrections` si hubo correcciones.

La copia ganadora `G`, al recibir `p2p.syncAck`:

1. Con `adjusted`, aplica `corrections` en orden a su copia (`removed`: quita la instancia de la zona y el asiento indicados, la última aparición si la zona la tiene dos veces, y en la fila deja `null`; `addedToOwnerDiscard`: agrega la carta al final del descarte de `S`) y fija el `handCount` y el `deckCount` de `S` con `ownerCounts`. Su propia mano y su propio mazo no cambian. Si un `addedToOwnerDiscard` nombra una instancia que `G` tiene en su propia mano o su mazo, **no lo aplica** (la carta no puede estar en los dos sitios y lo privado de `G` lo decide `G`), sigue con las demás correcciones y pasa directo al paso 3 con `unresolved: true`.
2. Recalcula la huella. Si coincide con `copy.publicHash` del acuse, las copias quedan iguales y agrega `copiesDiverged` a su registro.
3. Si no coincide, los dos juegos agregan `copiesDiverged` con `unresolved: true`, conservan su copia y no vuelven a pisar en esa sesión. El siguiente `p2p.hello` vuelve a detectar la diferencia y repite el proceso una vez. La partida no se bloquea (D-57).

Las correcciones solo tocan zonas públicas, así que nunca revelan la mano ni el mazo de nadie: una carta que se quita por `inOwnerPrivateZone` ya la conocía `G`, y una que se agrega al descarte pasa a ser pública como cualquier descarte. Una carta quitada por `unknownInstance` sale del juego en las dos copias (ADR 002, sección 3.9).

### 10.6 Reproducción de turnos (mecanismo principal, D-70)

La partida libre se desincroniza como mucho una ronda: 2 turnos en 1 contra 1. Cuando una copia va atrás dentro de ese margen, se pone al día aplicando con el motor los registros de los turnos que le faltan. La sección 10.5 queda como respaldo.

**Qué guarda cada copia.** Los registros de los turnos de la última ronda (los 2 últimos turnos terminados, propios y del rival), cada uno en la versión para el rival (`turnRecord`) y con su identificador: número de turno y huella del estado público al final de ese turno (`turnMark`). Además, la marca de la base: el estado anterior al registro más antiguo (su huella es el `prevPublicHash` de ese registro). Al guardar un registro nuevo, se descarta el más antiguo. Ningún registro trae la mano, el orden del mazo ni la semilla de nadie.

**Último turno en común.** Con los dos `p2p.hello` (o con el `copy` de un `p2p.turnAck` con `outOfOrder`), sea `A` la copia con mayor `lastTurnNumber` y `B` la otra, `t` el `lastTurnNumber` de `B` y `n` el de `A`:

1. Si `n = t`: con la misma huella, las copias coinciden y no se hace nada; con huellas distintas, respaldo (sección 10.4, paso 4).
2. Si `n - t` es mayor que 2 (más de una ronda), o `t` no está en los `lastTurns` de `A`, o está con otra huella: respaldo.
3. Si no: `A` envía `p2p.catchUp` con `from` igual a la marca de `t` y los registros `t + 1` a `n`, en orden. Hasta recibir el `p2p.catchUpAck`, `A` no envía ningún `p2p.turn` (los turnos que juegue mientras tanto quedan pendientes).

**El receptor `B`** (`p2p.catchUp`):

1. Comprueba que `from` es su `copy.lastTurnNumber` con su `copy.publicHash`, y que los registros son consecutivos y encadenados (el `prevPublicHash` de cada uno es el `publicHash` del anterior; el del primero, `from.publicHash`). Si no: `diverged` con `turn-out-of-order` o `previous-hash-mismatch`, sin aplicar nada.
2. Aplica cada registro en orden, con las comprobaciones de la sección 10.4, paso 3 (plazo de 48 horas con su reloj, legalidad y huella final). Un turno ya entregado no se vuelve a comprobar contra el plazo: no se comprueba en un registro propio ni en un registro del rival seguido de uno propio (`B` lo aplicó y lo acusó antes de jugar el suyo). Se detiene en el primero que falla, sin aplicarlo ni aplicar los siguientes; los ya aplicados se quedan.
   - **Registro del rival:** igual que un `p2p.turn` (ADR 002, sección 3.4).
   - **Registro propio** (solo con atraso de 2 turnos: los turnos alternan, así que uno de los dos es de `B`; pasa si `B` volvió a una copia guardada anterior). `B` lo reproduce con su propia mano, su mazo y su generador al final de `t`: cada carta que el registro revela tiene que ser la misma instancia en la zona privada que dice el registro, y los robos se repiten con el generador, así que salen iguales. Si una carta revelada no coincide: `illegal-turn`.
3. Responde `p2p.catchUpAck`: `applied` si aplicó todos y la última huella coincide; `outOfTime` si un registro llegó después de las 48 horas (no cuenta, D-48); `diverged` en los demás casos. `appliedThroughTurnNumber` dice hasta qué turno llegó.
4. Con `diverged`, se sigue con el respaldo y **gana siempre la copia `A`**, la que envió los registros, también si `B` aplicó todo y solo la huella final es distinta (decisión del humano, D-73: no se usa el desempate por fecha ni por creador). `A` envía `p2p.syncState` y `B` responde `p2p.syncAck` (sección 10.5).

**Al recibir el `p2p.catchUpAck`** (`A`): con `applied` u `outOfTime`, los turnos hasta `appliedThroughTurnNumber` quedan **entregados** (ADR 002, sección 3.5) y `A` actualiza ahí su último estado sincronizado; con `diverged`, también los aplicados antes del que falló, y sigue el respaldo. Después `A` puede volver a enviar `p2p.turn`.

**Propiedades.** Nadie toca la mano ni el mazo del otro: los registros solo traen lo jugado y lo revelado, y las cantidades salen de los eventos. Con los mismos registros y la misma base, las dos copias llegan a la misma huella (RNF-04). Los eventos de los turnos reproducidos son los del registro y sirven para la repetición del turno del rival (RF-27b). Un `p2p.catchUp` con más de 2 registros no cumple el esquema (`examples/invalid/messages/p2p-catch-up-mas-de-una-ronda.json`).

## 11. Datos de cartas

- Esquema: `cards.schema.json`. Un archivo contiene una lista de definiciones con `schemaVersion`, `dataVersion` y `testOnly`.
- Las definiciones con `testOnly: true` tienen identificadores `test-...` y solo las cargan los tests (cartas de prueba de DR-14 y DR-33). El juego no carga esos archivos.
- **Disparadores** (`trigger`): `onPlay` y `ally` son automáticos; `expend` y `selfSacrifice` son acciones accionables manuales (RF-22). No hay un campo aparte que lo diga.
- **Selectores**: `championSelector` (`owner`, `mode`: `chosen` respeta los guardias, `all` y `highestDefense` los ignoran) y `counter` para los efectos que cuentan cartas en juego (se recalculan, DR-19).
- **Efectos**: lista cerrada en `effect`. Para una carta que necesite una operación nueva, primero se agrega aquí.
- **Marca "orden importa"**: `orderMatters`, por defecto `false`. La llevan solo las 7 cartas de `docs/negocio/cartas-orden-importa.md`. Ejemplos: Toque mortal y Lys la Invisible en `examples/cards/set-base-ejemplo.json`.
- **Gema de fuego**: `supplyPile: true` y `sacrificeTo: supplyPile` (DR-13, DR-24).
- **Huella de los datos de cartas**: SHA-256 de la serialización JCS de la lista de archivos cargados (solo los que no son de prueba), ordenados por nombre de archivo. Va en `config.cardData.hash`.
- Los archivos reales viven en `backend/` y los edita el agente Backend en el MVP (D-61). El motor rechaza al cargar lo que el esquema no puede comprobar: que `ally` solo aparezca en cartas con facción, que no haya dos habilidades con el mismo disparador y que los identificadores sean únicos.

Ejemplos completos en `examples/cards/set-base-ejemplo.json`: Bruto orco (gasto y aliado, guardia), Influencia (autosacrificio), Toque mortal y Lys la Invisible (marca), Matón callejero (opción "o"), Chamán lobo (cuenta recalculable) y Gema de fuego (pila propia).

## 12. Huellas

- **Identificador de un turno** (`turnMark`, D-70): número de turno y huella del estado público al final de ese turno. Es lo que comparan los juegos para encontrar el último turno en común (sección 10.6).
- **Huella del estado público**: SHA-256 de la serialización RFC 8785 (JCS) de la proyección pública (`public-projection.schema.json`), en hexadecimal en minúsculas. JCS fija el orden de las claves y el formato de los números; el orden de las listas lo fija la sección 4.
- **Momento de cálculo.** Siempre sobre el estado al final de un turno: después de la fase de robo (DR-21) del turno que termina y antes del paso 1 de DR-07 del siguiente. En ese momento `turnNumber` es el del turno que terminó, `activeSeat` el asiento que lo jugó y `phase` vale `betweenTurns` (o `ended` si la partida terminó en ese turno). En la creación se calcula antes del turno 1, con `turnNumber: 0`, `activeSeat` igual al asiento que empieza y `phase: betweenTurns`. `p2p.turn.prevPublicHash` es la huella al final del turno anterior; `publicHash`, la del turno enviado; `copyStatus.publicHash` y la proyección de `p2p.syncState` corresponden a `lastTurnNumber`. Un turno a medio jugar nunca entra en la huella.
- Sigue sirviendo con D-57: detecta que las copias no coinciden y deja el aviso en el registro (`copiesDiverged`).

## 13. Validación en CI (`contract-lint`)

Propuesta del Arquitecto. Las versiones exactas quedan **pendientes**: las fija la sesión principal al crear el job, probándolas en local (no tengo terminal ni red para comprobarlas).

- Herramienta propuesta: `ajv-cli` con `ajv-formats` (Node, ya se usa `npx.cmd` para el linter de documentos), en modo 2020-12 y estricto. Alternativa equivalente: `check-jsonschema` (Python).
- Comprobaciones:
  1. Cada esquema de `schemas/` compila en modo estricto, con todos los demás cargados como referencias.
  2. Cada archivo de `examples/messages/` valida contra `schemas/message.schema.json`.
  3. Cada archivo de `examples/cards/` valida contra `schemas/cards.schema.json`; `examples/config/` contra `config.schema.json`; `examples/invitation/` contra `invitation.schema.json`; `examples/result/` contra `result.schema.json`.
  4. **Ejemplos negativos.** Cada archivo de `examples/invalid/messages/` debe **fallar** contra `message.schema.json`, y cada uno de `examples/invalid/cards/` contra `cards.schema.json`. El job falla si alguno valida. Con `ajv-cli` se usa `ajv test ... --invalid`. Cubren las reglas que el esquema sí puede comprobar: ninguna definición pública lleva `orderMatters` (`s2c-match-started-con-orden-importa.json`), la vista es un objeto cerrado (`s2c-update-vista-con-campo-extra.json`, con un campo `rngSeed`) , un archivo con `testOnly: false` no acepta cartas `test-` (`carta-de-prueba-en-archivo-normal.json`) y una reproducción de turnos no trae más de una ronda (`p2p-catch-up-mas-de-una-ronda.json`, 3 registros). Cada ejemplo negativo es una copia de uno válido con un solo cambio, para que falle por ese motivo y no por otro. En `p2p-catch-up-mas-de-una-ronda.json` el cambio es el mínimo para llegar a 3 registros: se agrega un tercer registro válido, encadenado con los anteriores.
- Forma del comando (por grupo; la sesión principal ajusta la sintaxis exacta y quita de `-r` el esquema que va en `-s`):

```text
npx.cmd --yes ajv-cli@<versión pendiente> validate --spec=draft2020 --strict=true -c ajv-formats@<versión pendiente> -s contract/schemas/message.schema.json -r "<los demás esquemas>" -d "contract/examples/messages/*.json"
```

- El job usa `paths: contract/**` y versiones exactas, nunca `latest`.
- **Decisión del humano (T-007b, D-71):** `contract-lint` corre con `strictTypes` y `strictRequired` desactivados (`--strict-types=false --strict-required=false` en `ajv-cli`; `strictTypes: false, strictRequired: false` con `Ajv2020`). Con esas dos comprobaciones activas la compilación falla porque las propiedades llegan por `$ref`, `allOf` o `if/then` (mensajes que heredan del sobre, eventos que heredan de `eventBase`, registros de turno que heredan de `turnRecordFields`), sin errores de contenido. El resto del modo estricto sigue activo. Versiones probadas por la sesión principal en T-007: `ajv` 8.20.0 y `ajv-formats` 3.0.1 (`docs/reviews/T-007.md`). Comandos en `docs/planes/T-007b-arquitecto.md`.

## 14. Versionado

- `protocolVersion` es la versión mayor del protocolo. Como los objetos son cerrados, cualquier cambio en un mensaje sube `protocolVersion` y la versión de este documento.
- Cambios en descripciones o ejemplos que no cambian lo que se acepta: solo sube la versión del documento (parche).
- Excepción mientras no haya implementación: los cambios de mensajes suben solo la versión del documento y `protocolVersion` sigue en `1`. Así pasó de v1.0.0 a v1.1.0 con la reproducción de turnos (D-72). La excepción termina con el primer PR que agregue DTOs en `backend/Protocol/` o con la primera build entregada a un jugador, lo que pase antes. Desde ahí, todo cambio incompatible sube `protocolVersion`.
- `schemaVersion` versiona por separado los documentos que se guardan en disco: resultado, proyección y archivo de cartas.
- En la partida libre, si un jugador actualiza el juego y el protocolo cambió, la conexión se rechaza con `protocol-version-mismatch` hasta que los dos tengan la misma versión. Los datos de cartas no son problema: cada partida libre guarda los suyos (D-59).

## 15. Lo que el esquema no comprueba

Lo comprueban los tests de `backend/Tests/`:

- Las reglas de la sección 9 (quién ve qué).
- Que `correlationId` exista en las respuestas que lo requieren y apunte a un mensaje real.
- Que `seq` sea consecutivo dentro de un turno y que `pointOfNoReturn` corresponda a DR-50 a DR-52.
- Que los identificadores de carta de los mensajes existan en los datos de cartas.
- Que `max` sea mayor o igual que `min` en elecciones y sacrificios.
- Que la última marca de `p2p.hello.lastTurns` sea `copy.lastTurnNumber` con `copy.publicHash`, y que las marcas vayan de la más antigua a la más reciente.
- La ida y vuelta de cada DTO de `backend/Protocol/` contra estos ejemplos (ADR 001, sección 5).
