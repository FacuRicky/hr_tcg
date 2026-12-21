# ADR 002 - Sincronización de la partida libre

- Estado: aceptado (aprobado por el humano en T-007, parte 2; D-55 del diseño)
- Tarea: T-007
- Autor: agente Arquitecto
- Resuelve: DO-12 de `docs/02-diseno-solucion.md`. Enmienda la opción C del ADR 001 (sección 2.2) solo para la partida libre.
- Decisiones del humano que este ADR implementa sin reabrirlas: D-20, D-21, D-27, D-48 (P-14) y RF-09, RF-09b, RF-27, RF-27b y RF-28 del diseño.
- Segunda vuelta (T-007, parte 2): el humano cerró DO-14 (la copia más nueva gana, D-57), DO-15 (la rendición no entregada cuenta, D-58), DA2-01 (dirección editable, D-60) y DA2-02 (cada partida guarda sus datos de cartas, D-59), y descartó la firma de los turnos para el MVP (DF-06 del ADR 001). Los mensajes están en `contract/schemas/p2p.schema.json`.

## 1. Contexto

La partida libre (RF-09b) no tiene límite por turno ni pausa: cada jugador juega su turno cuando quiere, aunque el rival tenga el juego cerrado, y la partida dura como máximo 48 horas desde su creación (RF-09). El humano ya decidió el qué:

- D-21: cada uno juega cuando quiere; el movimiento se envía al rival al terminar el turno y los dos sincronizan el estado.
- D-27: se envía el registro exacto del turno; la mano y el mazo de cada jugador no salen de su PC.
- D-48 (P-14): un turno que no se entregó al otro juego antes de las 48 horas no cuenta.
- No hay nube en el MVP: los movimientos solo viajan cuando los dos juegos están abiertos a la vez.

El ADR 001 tiene un servidor autoritativo dentro del juego del anfitrión (opción A). Esa opción no sirve aquí: si el anfitrión tiene el juego cerrado, el invitado no puede jugar su turno, y RF-09b exige que pueda. La opción C del ADR 001 (lockstep con una sola semilla) se descartó porque quien tiene la semilla conoce la mano rival y el orden de los mazos.

Hay un hecho del set base que este ADR aprovecha: **ninguna carta necesita, durante el turno de un jugador, la mano o el mazo del rival.** Lo que el rival tiene que elegir (los descartes forzados) se resuelve al comienzo de su propio turno (DR-07, DR-08). Todo lo que hace un jugador en su turno depende solo de su información privada y de la información pública.

## 2. Opciones consideradas

| Opción | Descripción | A favor | En contra |
|---|---|---|---|
| A | El anfitrión es el servidor también en la partida libre; el estado vive solo en su PC. | Una sola autoridad; la información oculta queda igual que en la partida con tiempo. | Solo se juega con el anfitrión conectado: contradice RF-09b y D-21. |
| B | Lockstep con una sola semilla (opción C original del ADR 001): los dos juegos tienen el estado completo y se intercambian intenciones. | Muy simple: cada juego reproduce las jugadas del otro. | Cada juego conoce la mano y el mazo del rival: contradice D-27 y DR-41. |
| C (elegida) | **Copias locales con información parcial.** Cada juego guarda su copia y ejecuta el motor. Cada jugador baraja su mazo con una semilla propia que no sale de su PC; el mercado usa una semilla compartida. Al terminar el turno se envía el registro del turno con lo que se reveló; el otro juego lo aplica a su copia, comprueba que es legal con lo que sabe y compara una huella del estado público. | Cumple D-21, D-27 y RF-09b sin servidor. Cada juego valida el turno del otro en todo lo público. Pasar a la nube es agregar un buzón que guarda registros, sin ejecutar el motor. | El rival no puede comprobar que los robos del otro fueron honestos. El motor tiene que soportar cartas ocultas del rival. Hay que detectar copias que dejan de coincidir. |
| D | Compromiso criptográfico de cada mazo (barajado verificable, "mental poker"). | Los robos se podrían verificar al final. | Mucha complejidad criptográfica para partidas entre amigos con récords no verificables (ADR 001, 3.11). Queda como camino futuro. |
| E | Buzón o servidor de partidas en la nube desde el MVP. | Entrega sin coincidir conectados y notificaciones. | La nube está fuera del MVP (D-21, backlog 5). Un servidor de partidas exige un VPS (DF-02): Vercel no ejecuta .NET. |

## 3. Decisión

Se adopta la opción C.

### 3.1 Copia local de cada juego

Cada juego guarda una **copia local** de la partida, con:

- **Estado de partida parcial:** la información propia completa (mano, orden del mazo, descarte) y la del rival parcial: sus zonas públicas completas (en juego, descarte, sacrificios, vida) y su mano y su mazo como cartas ocultas, de las que solo se conoce la cantidad.
- **Generador propio:** el estado del generador aleatorio del propio mazo. El del rival no está en esta copia.
- **Generador del mercado:** compartido; los dos juegos tienen el mismo.
- **Datos de cartas de la partida (D-59):** el contenido completo de los JSON de cartas con los que se creó la partida, con su versión y su huella. El motor de esa partida usa estos datos y no los del juego instalado, así que actualizar el juego no rompe las partidas libres en curso.
- **Sesión de la partida libre:** identificador de la partida, configuración, versión y huella de los datos de cartas, fecha de creación en UTC, identidad de los dos jugadores (UUID, D-53), dirección y credencial para conectarse con el otro juego, número del último turno entregado, **último estado sincronizado** (el estado al final del último turno entregado), huellas del estado público y la **cola de movimientos pendientes**.

Se guarda en `user://` de cada jugador, un archivo por partida (por ejemplo `user://partidas-libres/<id-partida>.json`), con versión de esquema. La escritura es atómica (archivo temporal y renombrado) para no perder la partida si el juego se cierra a mitad de escritura. La sesión decide qué guardar; la escritura en `user://` la hace el adaptador de `frontend/`, porque la ruta es de Godot. La copia guardada nunca contiene la mano, el mazo ni la semilla del rival.

### 3.2 Creación de la partida y semillas

La creación necesita a los dos jugadores conectados: el creador muestra el código de invitación (dirección, puerto y token de un solo uso, como en la partida con tiempo) y el invitado se une por ENet con DTLS. En esa conexión:

1. Los dos juegos comprueban que tienen la misma versión y la misma huella de los datos de cartas. Si no coinciden, la unión se rechaza con `card-data-mismatch`. Desde ese momento cada copia guarda esos datos (sección 3.1, D-59).
2. **Semilla del mercado con compromiso previo.** El creador genera un aporte aleatorio `a` y envía su huella SHA-256. El invitado genera y envía su aporte `b`. El creador revela `a` y el invitado comprueba la huella. La semilla del mercado es SHA-256 de `a` seguido de `b`. Ninguno de los dos elige la semilla solo.
3. Quién empieza (D-15) se sortea con el generador del mercado, así los dos juegos llegan al mismo resultado.
4. Cada juego genera en su PC la semilla de su propio mazo y no la envía.
5. El creador entrega al invitado una **credencial de partida** para reconectarse en las siguientes sesiones (mismo mecanismo que D-54, pero válida hasta que la partida libre termina).
6. Los dos guardan la copia local con la fecha de creación que fijó el creador.

Los aportes, las semillas y la credencial se generan con un generador criptográfico en `backend/Server/`, nunca en `backend/Rules/` (ADR 001, sección 5). Las semillas no aparecen en los registros.

### 3.3 Jugar el turno propio

- El jugador activo juega contra su copia local a través del mismo servidor de partida de `backend/Server/`, con la conexión en memoria de `IGameConnection`. La interfaz recibe la misma vista filtrada que en cualquier otra partida.
- Deshacer (RF-28) funciona igual que en la partida con tiempo y solo en la copia local. Las jugadas deshechas no se envían (CA-711).
- Al terminar el turno, la sesión arma el **registro del turno**: los eventos públicos en orden (RF-27) y, para cada carta propia que pasa de una zona oculta a una pública (jugada, descartada, sacrificada desde la mano o el mazo, revelada), su identidad en ese momento. Los robos, el rebarajado del propio descarte y la mano siguiente (RF-25b) solo aparecen como cantidades. El registro lleva el número de turno, la huella del estado público antes del turno y la huella después.
- El registro se agrega a la cola de movimientos pendientes y la copia se guarda **antes** de dar el turno por terminado en pantalla, para que un cierre del juego no lo pierda.

### 3.4 Aplicar el turno del rival

Al recibir un registro, el otro juego:

1. Si el turno ya lo tenía aplicado, responde con el mismo acuse (la entrega es idempotente por número de turno). Si no, comprueba en este orden: el plazo de 48 horas (sección 3.5; si venció, `outOfTime`), que el número de turno es el siguiente que espera (si no, `outOfOrder`) y que la huella anterior del registro es la de su copia. Si la huella anterior no coincide, no aplica el turno y responde `diverged` con el error `previous-hash-mismatch`: las copias ya eran distintas antes de este turno, y gana la del remitente, que tiene un turno más (sección 3.6).
2. Aplica los eventos a su copia con el motor, en orden. Cada carta revelada sale de las cartas ocultas de la zona que corresponde (el motor comprueba que la cantidad alcanza). Comprueba la legalidad pública de cada jugada: costes, oro y combate, guardias (DR-32), turnos estrictos (DR-08), no atacar con cartas en la mano (DR-36, con la cantidad de cartas en la mano), puntos sin retorno y elecciones válidas.
   Si un evento no es legal, no aplica el turno y responde `diverged` con `illegal-turn`.
3. Calcula la huella del estado público y la compara con la del registro. **Momento de la huella:** el estado al final del turno, después de su fase de robo (DR-21) y antes del paso 1 de DR-07 del turno siguiente; en ese estado `turnNumber` es el del turno que terminó, `activeSeat` el asiento que lo jugó y la fase es `betweenTurns` (`ended` si la partida terminó). En la creación se calcula antes del turno 1, con turno 0 y el asiento que empieza. Un turno a medio jugar nunca entra en la huella.
4. Responde con un **acuse**: `applied` si la huella coincide, o `diverged` si no coincide (el turno queda aplicado). El orden completo de las comprobaciones y los estados está en `contract/README.md`, sección 10.4.
5. Empieza su propio turno con DR-07 (contador, multiplicador, fatiga, derrota y descartes pendientes) sobre su copia. Ese cálculo solo usa información pública y propia, así que el otro juego llega al mismo estado público cuando reciba el turno siguiente.

El receptor no reproduce el azar del rival: recibe las cantidades y las identidades reveladas. Por eso el motor es determinista en los dos sentidos que pide el ADR 001: la misma copia local y el mismo registro producen siempre el mismo estado.

### 3.5 Movimientos pendientes, entrega y límite de 48 horas

- **Conexión entre juegos.** Mientras una partida libre esté en curso y el juego del creador esté abierto, el creador escucha en el puerto de la invitación; el juego del invitado intenta conectarse al abrirse y cada cierto tiempo a la dirección guardada, con la credencial de partida. Es el mismo requisito de puerto que la partida con tiempo (ADR 001, 3.6).
- **Dirección del creador (D-60).** La dirección es la que el creador escribió en la invitación. Si cambia (IP dinámica sin Tailscale), el invitado puede editar la dirección guardada de esa partida en la lista de partidas en curso; el creador le pasa la nueva por su cuenta. La credencial de partida no cambia.
- **Al conectarse**, los dos juegos intercambian el número del último turno que cada uno aplicó y su huella. El que tiene movimientos pendientes los envía en orden.
- **Turno entregado.** Un turno queda entregado cuando el receptor lo aplica y envía el acuse. Lo decide el reloj UTC del receptor en ese momento: si ya pasaron las 48 horas, el receptor responde "fuera de plazo", no lo aplica y los dos juegos se quedan con el último estado sincronizado (D-48, CA-707).
- **Remitente sin acuse.** Mientras no llegue el acuse, la copia del remitente guarda el estado después de su turno y, aparte, el último estado sincronizado. Si vencen las 48 horas sin acuse, el resultado se calcula con el último estado sincronizado.
- **Resultado a las 48 horas** (RF-09, D-20). Cada juego lo calcula con su último estado sincronizado cuando detecta el vencimiento: con el juego abierto, al momento; con el juego cerrado, al abrir la lista de partidas en curso (CL-20). Si en ese momento los dos están conectados, comparan la huella del estado sincronizado antes de guardar el resultado.
- **Rendición (D-58).** El que se rinde termina la partida en su juego al momento y guarda el resultado. La rendición viaja como movimiento pendiente (`p2p.surrender`) y **cuenta como rendición aunque se entregue después de las 48 horas**: si el otro juego ya había guardado el resultado por vida, lo reemplaza por la rendición al recibirla. Una rendición posterior al vencimiento no existe: con la partida terminada en el propio juego no se puede rendir.

### 3.6 Copias que no coinciden

**Huella del estado público.** SHA-256 de la serialización canónica RFC 8785 (JCS) de la **proyección pública** del estado, definida en `contract/schemas/public-projection.schema.json`. Incluye la configuración, el número de turno, el jugador activo, la fase, la vida, las cartas en juego con su estado y su daño, las pilas de descarte en orden, la pila de sacrificio, la fila de mercado, el orden del mazo de mercado (los dos lo conocen), las gemas de fuego, la cantidad de cartas de la mano y del mazo de cada jugador, los descartes pendientes, el multiplicador y el turno en que se agotó el mercado. No incluye la mano ni el orden del mazo de nadie, los generadores propios, el historial para deshacer ni los datos de la sesión.

Se detecta una copia distinta cuando la huella no coincide (la huella anterior o la final de un turno recibido, o al intercambiar `p2p.hello`) o cuando un turno del rival no es legal en la copia propia. La huella se calcula siempre en el momento que fija la sección 3.4, paso 3. Las causas posibles son un error del motor o un juego modificado. Los datos de cartas ya no son causa: cada partida guarda los suyos (D-59).

**Qué se hace (decisión del humano, D-57): la copia más nueva pisa a la otra, sin bloqueo.**

- **Más nueva** es la de mayor número de turno (último turno terminado que contiene la copia). Si empatan, la de fecha y hora de última modificación más reciente, cada una con el reloj de su juego. Si también empatan, gana la copia del creador (D-67, desempate técnico para que el resultado sea siempre el mismo).
- Consecuencia del criterio: si un turno llega, el receptor lo aplica y la huella no coincide, las dos copias tienen el mismo número de turno y suele ganar la del receptor, que se modificó después. Si el turno no es legal en la copia del receptor o su huella anterior no coincide, el receptor no lo aplica, se queda con un turno menos y gana la del remitente.
- La copia ganadora envía su proyección pública completa al final de su último turno (`p2p.syncState`). Regla (D-67): **la proyección ganadora manda solo en lo público común** (mercado, vidas, turno, fase, multiplicador, reservas, descartes pendientes, cartas en juego y pilas públicas); **la mano y el mazo de cada jugador, en contenido, orden y cantidad, los decide siempre su dueño.** Ninguna copia mueve cartas entre la mano y el mazo de otro jugador. En concreto, la copia que se pisa:
  - Conserva su mano, su mazo y su generador tal como los tenía, con sus cantidades, aunque la proyección diga otras.
  - Quita de las zonas públicas de la proyección las instancias repetidas, las que ella tiene en su mano o su mazo, y las que aparecen en sus zonas públicas sin ser cartas suyas. Estas últimas se rechazan.
  - Pone al final de su descarte las cartas suyas que tenía en una zona pública y que la proyección no muestra en ninguna, para no tocar la mano ni el mazo y no perder cartas.
  - Responde con sus cantidades y la lista ordenada de correcciones (`p2p.syncAck`, `adjusted`). La ganadora las aplica y las dos copias quedan con la misma huella. Si aun así no coinciden, las dos lo anotan en el registro y lo reintentan en la sesión siguiente, sin bloquear la partida.

  El algoritmo paso a paso está en `contract/README.md`, sección 10.5.
- **La huella sigue sirviendo:** detecta la diferencia y deja un aviso en el registro de los dos juegos (evento `copiesDiverged`, con el turno, la copia ganadora, las dos huellas y la cantidad de correcciones del dueño, incluidas las instancias rechazadas), para que los jugadores sepan que se corrigió el estado. El juego guarda además un informe de diagnóstico en `user://` con el registro conflictivo y las dos huellas, sin información privada del rival (la copia no la tiene).
- Se descartaron bloquear la partida y terminarla sin resultado (propuesta anterior del Arquitecto) y volver al último estado común.

### 3.7 Relojes

- La fecha de creación y el límite de 48 horas viven en la sesión (`backend/Server/`), nunca en `backend/Rules/`. El estado de partida sigue sin relojes.
- La sesión recibe el reloj por una interfaz (por ejemplo `IClock`), para probar el vencimiento en los tests sin esperar 48 horas.
- Cada juego muestra el tiempo restante con su propio reloj (CA-705). La entrega de un turno la decide el reloj del receptor (sección 3.5), así que un desfase entre los dos PC solo afecta a turnos entregados justo en el límite.

### 3.8 Encaje con las reglas de aislamiento del ADR 001

| Regla del ADR 001 (3.3) | En la partida libre |
|---|---|
| 1. Motor sin Godot y determinista | Se mantiene. El motor agrega dos capacidades: un estado con cartas ocultas del rival (cantidad conocida, identidad desconocida hasta que se revelan) y la operación "aplicar el registro de un turno del rival". El estado tiene un generador por jugador para su mazo y uno compartido para el mercado, todos con semilla. El estado completo de la partida con tiempo y del simulador es el caso en que no hay cartas ocultas. Las semillas se generan en `backend/Server/`. |
| 2. Servidor autoritativo | No hay un servidor único. El servidor de partida local de cada juego es la autoridad sobre el turno de su jugador y el validador del turno del rival. La interfaz sigue sin calcular reglas: recibe la vista filtrada. |
| 3. Mensajes como DTOs | Los mensajes entre juegos (creación, turno, acuse, estado de sincronización) son DTOs documentados en `contract/`. |
| 4. Red detrás de una interfaz | El transporte entre juegos vive en el adaptador de red de `frontend/`, junto con las RPC. La sesión de `backend/Server/` recibe y devuelve DTOs. |
| 5. Estado serializable | La copia local completa (estado parcial, generadores y sesión) se guarda y se restaura. |
| 6. Sin sincronización automática | Sin cambios: no se usan `MultiplayerSynchronizer` ni `MultiplayerSpawner`. |
| 3.7 Información oculta | La mano, el mazo y la semilla de cada jugador no salen de su PC. La copia local contiene el orden del propio mazo y del mazo de mercado: la interfaz no los muestra (DR-41), pero un juego modificado los puede leer (sección 3.9). |

**Condición para cartas futuras:** si una carta nueva necesita en el turno de un jugador la mano o el mazo del rival (por ejemplo "mira la mano de tu rival" o "el rival descarta ahora"), este modelo no alcanza y hay que revisar este ADR antes de agregarla. Negocio y el Arquitecto lo comprueban al diseñar cartas nuevas.

### 3.9 Riesgos aceptados

- **Trampa en los robos propios.** Un juego modificado puede elegir qué cartas roba o reordenar su mazo, y el rival no lo puede comprobar. Se acepta para partidas entre amigos, igual que la trampa del anfitrión del ADR 001 (3.5). Los récords del MVP no son verificables.
- **Lectura de información guardada.** Un jugador que modifique su juego o lea el archivo de `user://` puede ver el orden de su propio mazo y el del mazo de mercado.
- **Abandono en la creación.** El creador puede cancelar la creación después de ver el aporte del invitado y repetir hasta que la semilla le convenga. Exige saber calcular el mercado resultante; se acepta.
- **Sin notificaciones ni entrega diferida.** Sin nube, un turno solo viaja con los dos juegos abiertos. Un jugador puede perder un turno jugado si el rival no se conecta antes del límite (D-48).
- **Acuse perdido.** Si el acuse se pierde y los dos juegos no vuelven a conectarse antes del límite, el receptor cuenta el turno y el remitente no, y los dos récords pueden diferir. Se acepta porque los récords son locales y no verificables.
- **Juego actualizado a mitad de partida.** Los datos de cartas no son problema: cada partida guarda los suyos (D-59). Si la actualización cambia el protocolo, los dos juegos no se conectan (`protocol-version-mismatch`) hasta que los dos tengan la misma versión, y el tiempo hasta las 48 horas sigue corriendo.
- **La copia más nueva puede ser la equivocada.** Con D-57, si el error está en la copia más nueva (por ejemplo, un juego modificado que acaba de jugar), esa copia pisa a la correcta. Se acepta entre amigos: el registro avisa (`copiesDiverged`) y los récords no son verificables.
- **Relojes desfasados.** El desempate por fecha usa el reloj de cada juego; un PC con la hora mal puede ganar un empate que no le toca. Solo afecta a copias con el mismo número de turno.
- **Rendición que nunca se entrega.** Si el que se rinde no vuelve a conectarse, su juego guarda la rendición y el del rival guarda el resultado por vida a las 48 horas: los dos récords difieren (D-58). Se acepta, igual que el acuse perdido.
- **Sin firma de los turnos.** El humano descartó firmar los turnos en el MVP (DF-06 del ADR 001): la firma probaría quién envía un turno, no que el turno sea honesto, y entre amigos no aporta. Si se agrega, se puede hacer con ECDSA, incluido en .NET (`System.Security.Cryptography`).

### 3.10 Camino a la nube

- **Buzón de movimientos.** Una API HTTP (puede ir en Vercel, como la API de récords, DF-03) guarda por identificador de partida los registros de turno y los acuses, autenticados con la credencial de partida. Los juegos siguen ejecutando el motor y validando; el buzón no ejecuta reglas, así que no necesita .NET. Permite entregar turnos sin coincidir conectados y enviar notificaciones de "tu rival jugó".
- Con el buzón, la entrega de un turno la puede decidir el reloj del buzón en lugar del receptor, lo que elimina el riesgo del acuse perdido y del desfase de relojes.
- **Robos verificables.** Necesitan un servidor de partidas que no controle ningún jugador (DF-02) o la opción D. Se evalúa si los récords pasan a ser verificables (DF-01).

## 4. Consecuencias

- `backend/Rules/` tiene que modelar cartas ocultas y aplicar registros de turno del rival. Afecta al diseño del estado desde la oleada 2 (T-013), aunque la partida libre llegue en la oleada 5.
- `backend/Server/` agrega la sesión de la partida libre: semillas con compromiso previo, registro del turno, cola de pendientes, acuses, huellas, último estado sincronizado y reloj inyectado.
- `contract/` agrega los mensajes entre juegos (`p2p.*`), la proyección pública canónica para la huella y los errores `card-data-mismatch`, `turn-out-of-order`, `turn-out-of-time`, `previous-hash-mismatch`, `illegal-turn`, `seed-commitment-mismatch`, `unknown-match` e `invalid-match-credential`.
- La copia local guarda los datos de cartas de la partida (D-59): ocupa unos cientos de KB más por partida.
- El motor tiene que poder reemplazar la parte pública común de una copia con una proyección, conservando la mano y el mazo propios, y aplicar la lista de correcciones del dueño (D-57, D-67). Cada copia guarda su estado al final de su último turno, que es la base para pisar.
- `frontend/` agrega la conexión entre juegos para la partida libre, el guardado atómico en `user://` y la lista de partidas en curso.
- La partida con tiempo, el juego contra la IA y el simulador no cambian: siguen con el servidor autoritativo del ADR 001.
- El orden de los eventos de varios aliados que se habilitan a la vez tiene que ser fijo (RF-27), porque entra en la huella.
- Cartas futuras que lean información privada del rival en el turno propio requieren revisar este ADR (sección 3.8).

## 5. Verificación

| Qué | Chequeo automático propuesto |
|---|---|
| Convergencia | Test: dos copias locales creadas con los mismos aportes juegan turnos alternados con semillas privadas distintas; después de cada turno las huellas coinciden. |
| Información oculta | Test: la copia local y el registro del turno serializados no contienen la mano, el orden del mazo ni la semilla del rival. |
| Turno ilegal | Test: un registro con una compra sin oro suficiente, un ataque con cartas en la mano o una carta revelada de más no se aplica; el acuse es `diverged` y gana la copia del remitente. |
| Huella | Test: alterar un dato público del registro (por ejemplo el daño de un ataque) produce una huella distinta, se detecta y deja un `copiesDiverged` en el registro. |
| Copia más nueva | Tests: gana el mayor número de turno; con el mismo turno, la fecha más reciente; con las dos iguales, el creador. Después de `p2p.syncState` y `p2p.syncAck` las dos huellas coinciden y cada copia conserva su mano y su mazo (contenido, orden y cantidad). |
| Correcciones del dueño | Tests, uno por regla de `contract/README.md`, sección 10.5: instancia repetida, carta privada del receptor en una zona pública, instancia desconocida en una zona del receptor (se rechaza y queda `copiesDiverged`) y carta propia pública que falta en la proyección (va al final del descarte). |
| Huella anterior distinta | Test: un `p2p.turn` con `prevPublicHash` distinto no se aplica; el acuse es `diverged` con `previous-hash-mismatch` y gana la copia del remitente. |
| Datos de cartas | Test: una partida libre creada con unos datos sigue jugándose igual después de cambiar los JSON del juego. |
| Rendición | Test: una rendición entregada después de las 48 horas reemplaza el resultado por vida. |
| Idempotencia | Test: aplicar dos veces el mismo turno da el mismo estado y el mismo acuse. |
| 48 horas | Tests con reloj inyectado: CA-703, CA-704, CA-706 y CA-707. |
| Deshacer | Test: CA-711, el registro enviado no contiene el ataque deshecho. |
| Aislamiento | Los chequeos del ADR 001, sección 5, siguen valiendo: sin reloj ni azar sin semilla en `backend/Rules/`. |

## 6. Decisiones abiertas

No quedan decisiones abiertas en este ADR. Las de la primera versión se cerraron así:

| ID | Decisión | Resolución |
|---|---|---|
| DO-14 | Qué pasa si las copias no coinciden | La copia más nueva pisa a la otra, sin bloqueo (sección 3.6, D-57 y D-67). |
| DO-15 | Rendición no entregada antes de las 48 horas | Cuenta como rendición (sección 3.5, D-58). |
| DA2-01 | Dirección del creador entre sesiones | El creador escribe la dirección en la invitación y el invitado puede editar la guardada si cambió (sección 3.5, D-60). |
| DA2-02 | Partidas libres en curso al actualizar el juego | Cada partida guarda los datos de cartas con los que empezó (sección 3.1, D-59). |
