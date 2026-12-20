# 02 - Diseño de la solución

Estado: v1 (T-003). Decisiones abiertas reunidas en la sección 10.2: DO-04 (para Negocio en T-005) y DO-12 (sincronización de la partida libre, para el humano y el Arquitecto). Dueño a partir del merge: el Arquitecto (sección 3 del pipeline); los cambios de comportamiento necesitan el visto bueno de Negocio y del humano.

Fuentes: `docs/negocio/hero-realms-referencia.md` (reglas y cartas del juego físico), `docs/negocio/hero-realms-digital-vs-fisico.md` (cambios del juego digital, D1 a D11) y `docs/adr/001-stack-y-arquitectura.md` (stack y arquitectura).

## 1. Visión y alcance

Un clon de Hero Realms para PC, hecho en Godot y C#, para jugar con amigos en línea y servir de base para equilibrar el juego y ampliarlo (cartas nuevas, 2 contra 2, 4 contra jefe).

**El MVP es una partida 1 contra 1**: en línea entre dos humanos, o en el mismo PC contra una IA básica. Incluye:

- Las reglas del juego físico y los cambios del juego digital D1 a D5, D7 y D9 (ver la tabla de la sección 10.1).
- Las 80 cartas del mercado del set base, las gemas de fuego y el mazo inicial genérico (7 Gold, Ruby, Dagger, Shortsword, 50 de vida).
- Fila de mercado de 5 cartas.
- El jugador que crea la partida hace de servidor y el otro se une con un código de invitación.
- Partidas con tiempo por turno o libres (sin límite por turno, máximo 48 horas, cada uno juega cuando quiere).
- Una IA básica para jugar contra ella y para el simulador.
- Arte provisional dibujado por código.
- Récords guardados en local.
- Todo en español.

- Registro exacto de cada turno, repetición del turno del rival y deshacer hasta el último punto sin retorno.

**Fuera del MVP** (sección 11): clases de personaje, niveles, 2 contra 2, jefes, API de récords, Steam.

## 2. Requisitos funcionales (RF)

### 2.1 Partida en línea

| ID | Requisito |
|---|---|
| RF-01 | Un jugador puede **crear una partida** como anfitrión. El juego muestra un código de invitación que el anfitrión puede copiar. |
| RF-02 | Otro jugador puede **unirse** pegando el código de invitación. Si el código es válido y la partida tiene lugar, entra; si no, ve un mensaje de error claro. |
| RF-03 | Cuando están los dos jugadores, la partida empieza sola. Antes de empezar, cada jugador ve el nombre del otro. |
| RF-04 | El servidor de partida puede arrancar **sin pantalla** (`--headless`). El tipo de partida y el límite por turno se pasan como argumentos de arranque. Muestra por consola dos códigos de invitación, uno por jugador. |
| RF-05 | **Desconexión.** Si un jugador pierde la conexión, el otro ve un aviso al momento. Mientras el desconectado no sea el jugador activo, la partida sigue: el conectado termina su turno con normalidad. Esta regla vale **solo para partidas con tiempo**. Cuando le toca al desconectado, su temporizador corre y al agotarse pierde el turno (RF-08). Después la partida **se pausa**: nadie puede jugar. Al jugador conectado le aparece una cuenta atrás de 30 segundos con dos botones, **Finalizar partida** y **Esperar**. Si no elige nada en los 30 segundos, cuenta como Esperar (D-23). Mientras espera, el botón **Finalizar partida** sigue visible. Los 5 minutos cuentan desde el inicio de la pausa. Si el conectado pulsa Finalizar partida o pasan los 5 minutos, la partida termina y gana el conectado por abandono del rival (D-16). En una **partida libre** no hay pausa ni cuenta atrás: ver RF-09b. |
| RF-05b | **Reconexión durante la pausa** (partida con tiempo). Si el desconectado vuelve antes del final, la partida sigue con el turno del jugador conectado; el turno perdido no se recupera. |
| RF-06 | Un jugador puede **rendirse** en cualquier momento de la partida. Pierde y la partida termina. |
| RF-07 | **Tipo de partida.** Al crear la partida, el anfitrión elige: **con tiempo**, con un límite por turno de 40 segundos, 1 minuto o 3 minutos; o **libre**, sin límite por turno y con una duración máxima de 48 horas desde la creación. Los dos jugadores ven el tipo de partida y, si hay límite, el tiempo que le queda al jugador activo. |
| RF-08 | **Tiempo agotado.** En una partida con tiempo, si el jugador activo agota su tiempo, pierde el turno: se aplican la fase de descarte y la de robo como si hubiera terminado el turno, sin resolver lo pendiente. |
| RF-09 | **Límite de 48 horas.** En una partida libre, al cumplirse 48 horas desde la creación la partida termina y gana el jugador con más vida. Con la misma vida, es empate. Si las 48 horas vencen con los juegos cerrados, se aplica esta regla con el último estado sincronizado en cuanto cualquiera de los dos abre la lista de partidas en curso. Los movimientos pendientes de envío después de las 48 horas no cuentan. |
| RF-09b | **Partida libre.** No hay límite por turno, pausa ni cuenta atrás: cada jugador juega su turno cuando quiere, aunque el rival no esté conectado. Al terminar el turno, se envía al juego del rival el registro exacto del turno (RF-27): cartas jugadas, habilidades, compras, daño hecho a cada objetivo y demás efectos, en orden. La mano y el mazo de cada jugador no salen de su PC: el rival recibe solo lo que se jugó o se reveló. Con eso, los dos sincronizan el estado y el rival puede ver la repetición (RF-27b). Si el rival no está conectado, el movimiento queda pendiente y se envía cuando los dos coincidan conectados. La partida se guarda en el PC de cada jugador y aparece en la lista de **partidas en curso**. Las 48 horas cuentan desde la creación aunque los juegos estén cerrados. Cómo se implementa la sincronización está en DO-12. Las notificaciones de "tu rival jugó" quedan para la etapa de la nube (backlog). |

### 2.2 Preparación

| ID | Requisito |
|---|---|
| RF-10 | Al empezar, el servidor baraja el mazo de mercado de 80 cartas y pone boca arriba tantas cartas como indique la configuración (5 por defecto). Las 16 gemas de fuego quedan en su pila, siempre visibles. |
| RF-11 | Cada jugador empieza con su mazo inicial y su vida inicial según la configuración. En el MVP, los dos tienen el mazo genérico y 50 de vida. |
| RF-12 | El servidor sortea quién empieza (D-15). El primero roba 3 cartas y el segundo 5. |

### 2.3 Turno

| ID | Requisito |
|---|---|
| RF-20 | En su fase principal, el jugador activo puede, en cualquier orden y cuantas veces pueda: jugar una carta de la mano, usar habilidades de gasto, aliado o sacrificio de sus cartas en juego, comprar cartas del mercado o gemas de fuego, y atacar con combate al rival o a sus campeones. |
| RF-21 | El jugador ve en todo momento su oro y su combate, y todo lo que lista DR-40. |
| RF-22 | **Habilidades automáticas (D4):** las habilidades de **gasto** y de **aliado** que no requieren ninguna elección se aplican solas en cuanto se cumplen sus condiciones. Las de **sacrificio** son siempre manuales, porque el jugador pierde la carta. Las que requieren una elección (objetivo, opción "o", efecto opcional "puedes") esperan a que el jugador elija. |
| RF-23 | **Elecciones:** cuando un efecto pide elegir, el jugador ve solo las opciones válidas. Si hay una sola opción obligatoria, se elige sola (D7). Un efecto opcional se puede rechazar. |
| RF-24 | **Fin de turno:** el jugador lo termina con un botón. Si le quedan habilidades sin usar, combate sin gastar o una carta que puede comprar, el juego le avisa y le pide confirmación (D9). |
| RF-25 | Al terminar el turno se aplica la fase de descarte y la de robo (DR-20 y DR-21), y el turno pasa al rival. |
| RF-26 | **Descarte forzado (D3):** si un efecto obliga al rival a descartar, el rival elige qué carta descartar al comienzo de su propio turno. |
| RF-27 | **Registro de la jugada.** El servidor guarda la secuencia exacta de lo que pasa en cada turno, en orden: cartas jugadas, habilidades usadas, compras, ataques con el daño hecho a cada objetivo, aturdimientos, sacrificios, descartes y vida ganada o perdida. El juego muestra ese registro a los dos jugadores. |
| RF-27b | **Repetición del turno del rival.** Cuando el rival termina su turno, el jugador puede ver su turno repetido paso a paso, en el mismo orden en que ocurrió. En una partida con tiempo lo ve mientras ocurre; en una partida libre, al recibir el turno. Las jugadas deshechas (RF-28) no aparecen en la repetición. |
| RF-28 | **Deshacer.** Durante su turno, el jugador puede deshacer su última acción, y repetir para deshacer varias, hasta el último **punto sin retorno** de su turno (DR-50). Por ejemplo, se puede deshacer el sacrificio de una carta, jugar una carta, usar una habilidad o un ataque. Deshacer devuelve el estado exactamente a como estaba antes de esa acción, incluidos oro, combate, vida y daño de los campeones. En una partida con tiempo, deshacer no devuelve el tiempo gastado. |

### 2.4 Fin de partida y récords

| ID | Requisito |
|---|---|
| RF-30 | La partida termina por uno de estos motivos, que forman una lista cerrada: **vida a 0** (DR-03), **rendición** (RF-06), **abandono del rival** (RF-05) o **límite de 48 horas** (RF-09). Los dos jugadores ven el resultado (victoria, derrota o empate) y el motivo. |
| RF-31 | Al terminar, cada jugador guarda en su PC el resultado de la partida: identificador, fechas, jugadores, resultado (ganador o empate), motivo, tipo de partida, configuración y versión de las cartas. |
| RF-32 | El jugador puede ver su **historial**: la lista de los resultados de sus partidas terminadas. Es distinto de la lista de partidas en curso (RF-09b). |

### 2.5 Equilibrio y simulación

| ID | Requisito |
|---|---|
| RF-40 | Los valores de las cartas (coste, defensa, efectos) y la configuración de partida (largo de la fila, mazo y vida inicial) se leen de archivos JSON. Cambiarlos no requiere recompilar. |
| RF-41 | El motor de reglas puede jugar una partida completa sin interfaz, a partir de una semilla y una lista de jugadas, y producir siempre el mismo resultado. Base del simulador. |
| RF-42 | **IA básica.** En su turno juega todas las cartas de su mano y usa todas sus habilidades de gasto y de aliado. No usa sacrificios. Después compra la carta más cara que pueda pagar con su oro, y repite mientras le alcance; con dos cartas del mismo coste elige la que está más a la izquierda en la fila, y las gemas de fuego van después de las cartas de la fila de su mismo coste. Ataca primero a los guardias del rival que pueda aturdir, del de más defensa al de menos, y después pone todo el combate restante contra el jugador. Ante una elección toma la primera opción válida en el orden que da el servidor y acepta siempre los efectos opcionales. Así es determinista con la misma semilla. |
| RF-43 | **Jugar contra la IA.** Desde el menú se puede empezar una partida contra la IA básica, en el mismo PC y sin red. Usa el mismo servidor de partida en memoria. La IA recibe la misma vista filtrada que un jugador humano y no corre en el cliente (ver la petición al Arquitecto en `docs/03-tareas.md`). |

## 3. Reglas de dominio (DR)

Resumen normativo de `hero-realms-referencia.md` con los cambios digitales aplicados. Si una regla de aquí contradice la referencia, manda esta y se corrige la referencia.

### 3.1 Recursos y vida

| ID | Regla |
|---|---|
| DR-01 | El oro y el combate se acumulan en reservas durante la fase principal y se pierden al terminar el turno. |
| DR-02 | La vida ganada se suma al momento, **sin superar la vida inicial del jugador** (tope de vida, D1). |
| DR-03 | Un jugador con 0 de vida o menos pierde al instante. Si pasa durante el turno del rival, el turno no sigue. |
| DR-04 | **Fatiga (D2):** a partir del turno 40, al comienzo de su turno el jugador activo recibe 1 de daño directo. Siempre 1, no aumenta. Los turnos se cuentan para la partida entera (turno 1 del primer jugador, turno 2 del segundo, etc.). |
| DR-05 | **Mercado agotado.** El mercado se agota en el momento en que la última carta del mazo de mercado pasa a la fila. Desde ese momento y hasta el final de ese turno, el multiplicador de daño es x2. Desde el comienzo del turno siguiente es x3 y se queda en x3 hasta el final de la partida. Los huecos que se abran después en la fila quedan vacíos. El mazo de mercado no se rehace con la pila de sacrificio. |
| DR-06 | **Cómo se aplica el multiplicador.** Se aplica en el momento de hacer daño, a cada unidad de daño: gastar N de combate contra un jugador o un campeón le hace N × multiplicador de daño, y el daño directo (incluida la fatiga) también se multiplica. Un campeón queda aturdido cuando el daño acumulado en el turno, ya multiplicado, llega a su defensa. El daño hecho antes de que cambie el multiplicador no se recalcula. No afecta al oro, a la vida ganada ni al combate de la reserva. |

### 3.2 Cartas y habilidades

| ID | Regla |
|---|---|
| DR-10 | Jugar una carta no cuesta nada. Las acciones y los objetos resuelven su habilidad principal al jugarse y van al descarte al final del turno. Los campeones entran preparados y se quedan en juego. |
| DR-11 | **Gasto:** solo con el campeón preparado. Lo deja gastado. Se puede usar el mismo turno en que entra. Un efecto de "preparar" permite usarlo de nuevo. |
| DR-12 | **Aliado:** se puede usar mientras haya en juego **otra** carta de la misma facción del mismo jugador, incluidos campeones gastados. Una vez por turno por carta. El orden en que se jugaron no importa. |
| DR-13 | **Sacrificio:** la carta va a la pila de sacrificio y su efecto se aplica. Una gema de fuego vuelve a su pila en lugar de ir a la de sacrificio. Una carta sacrificada por otro efecto no activa su propio sacrificio. |
| DR-14 | "Gastar" un campeón por efecto, o que entre gastado, no activa su habilidad de gasto. |
| DR-15 | Si un efecto no tiene objetivos válidos, se resuelve la parte que se pueda. |
| DR-16 | **Un solo modificador de compra (D5):** si varios efectos cambian adónde va la próxima carta comprada, vale solo el último activado. |

### 3.3 Mercado

| ID | Regla |
|---|---|
| DR-20 | **Fase de descarte:** se pierden el oro y el combate sobrantes; las acciones y los objetos en juego, y las cartas de la mano, van al descarte; se preparan los campeones propios. |
| DR-21 | **Fase de robo:** se roban 5 cartas. Si el mazo se vacía al robar o revelar, se baraja el descarte como mazo nuevo y se sigue. Si mazo y descarte están vacíos, se roban las que haya. |
| DR-22 | Comprar resta el coste de la reserva de oro y pone la carta en el descarte del comprador, salvo que un efecto diga otra cosa. Comprar no es jugar. |
| DR-23 | El hueco que deja una compra en la fila se rellena al momento con la siguiente carta del mazo de mercado. Si el mazo de mercado está vacío, el hueco queda vacío (DR-05). |
| DR-24 | Las gemas de fuego cuestan 2 y siempre se pueden comprar mientras quede alguna en su pila. |

### 3.4 Combate y guardias

| ID | Regla |
|---|---|
| DR-30 | El combate se puede repartir entre el rival y sus campeones en cualquier cantidad de ataques. |
| DR-31 | Un campeón queda aturdido cuando el daño recibido en el mismo turno llega a su defensa. Va al descarte de su dueño. El daño no aturdido se borra al final del turno. |
| DR-32 | Mientras un jugador tenga un **guardia preparado**, no se lo puede atacar, y sus campeones que no son guardias no pueden ser atacados ni elegidos como objetivo. Los guardias no protegen a otros guardias. Un guardia gastado no protege. |
| DR-33 | Los efectos sin objetivo ("todos los campeones", "el campeón con más defensa") y el daño directo ignoran a los guardias. |
| DR-34 | "Aturde al campeón objetivo" aturde sin gastar combate y respeta DR-32. |
| DR-35 | Un jugador no puede atacar ni elegir como objetivo de un efecto dañino a sí mismo ni a sus campeones. |

### 3.5 Puntos sin retorno

| ID | Regla |
|---|---|
| DR-50 | Una acción es un **punto sin retorno** si revela información nueva o usa el azar. A partir de ella no se puede deshacer nada anterior. Son puntos sin retorno: comprar una carta de la fila (sale una carta nueva del mazo de mercado); robar o revelar una carta del mazo; barajar el descarte para formar un mazo nuevo; cualquier efecto que use el azar. |
| DR-51 | Comprar una gema de fuego no revela nada y se puede deshacer. |
| DR-52 | Terminar el turno y terminar la partida (DR-03) son siempre puntos sin retorno. |
| DR-53 | Deshacer solo afecta a las acciones del jugador activo en su turno. No se pueden deshacer acciones del rival ni de turnos anteriores. |

### 3.6 Información oculta

| ID | Regla |
|---|---|
| DR-40 | Cada jugador ve su mano, su vida, la del rival, las cartas en juego de los dos, la fila de mercado, la cantidad de cartas de cada mazo y mano, y las pilas de descarte y de sacrificio. |
| DR-41 | Ningún jugador ve en su interfaz la mano del rival, el orden de ningún mazo ni la semilla del azar. Vale también para el anfitrión, aunque la partida libre guardada en su PC contenga ese estado (ADR 001, sección 3.5). |

## 4. Requisitos no funcionales

| ID | Requisito |
|---|---|
| RNF-01 | **Plataforma:** Windows 10 u 11 de 64 bits. Sin versión web. |
| RNF-02 | **Respuesta:** una jugada válida se refleja en la pantalla de los dos jugadores en menos de 300 ms en una red local o Tailscale. |
| RNF-03 | **Seguridad:** tráfico cifrado con DTLS. Token de invitación de un solo uso, que no aparece en los registros. El servidor valida cada jugada. |
| RNF-04 | **Determinismo:** la misma configuración, semilla y jugadas producen siempre el mismo estado. |
| RNF-05 | **Simulación:** el motor sin interfaz juega al menos 1.000 partidas por minuto en el PC del humano (objetivo orientativo, se mide cuando exista el simulador). |
| RNF-06 | **Accesibilidad:** facciones distinguibles también por la forma, no solo por el color. Toda acción de arrastre tiene un botón o tecla equivalente. |
| RNF-07 | **Idioma:** todo el juego en español, incluidos los nombres y textos de las cartas. Los nombres en inglés quedan solo como referencia interna en los datos, para cruzarlos con `hero-realms-referencia.md`. |
| RNF-08 | **Nombre del jugador:** se pide la primera vez que se abre el juego y se guarda en el PC del jugador, junto con un identificador único generado en ese momento. Más adelante se sincroniza con la API de récords. |

## 5. Casos límite

Negocio y Tests parten de esta lista.

| ID | Caso | Comportamiento esperado |
|---|---|---|
| CL-01 | Hay que robar con mazo y descarte vacíos | Se roban las que haya; no es error (DR-21). |
| CL-02 | Se vacía el mazo de mercado | Se activa el multiplicador de daño y los huecos siguientes quedan vacíos (DR-05, D-19). |
| CL-03 | Se acaban las 16 gemas de fuego | No se pueden comprar más hasta que alguna vuelva por sacrificio (DR-13). |
| CL-04 | Un efecto obliga a descartar y el rival no tiene cartas en la mano | No pasa nada. |
| CL-05 | Dos efectos de descarte sobre el mismo rival en un turno | El rival descarta las dos cartas al comienzo de su turno (D3). |
| CL-06 | Un efecto pide un objetivo y no hay ninguno válido | Se aplica el resto del efecto (DR-15). |
| CL-07 | El rival llega a 0 de vida a mitad del turno | La partida termina al instante; las habilidades pendientes no se resuelven. |
| CL-08 | La vida ganada superaría la vida inicial | Queda en la vida inicial (DR-02). |
| CL-09 | Se ataca a un guardia con menos combate que su defensa | Recibe el daño, no queda aturdido y sigue protegiendo. El daño se borra al final del turno. |
| CL-10 | Un efecto prepara un campeón que todavía no usó su gasto | Sigue preparado; el efecto no tiene consecuencia. |
| CL-11 | Un jugador intenta actuar fuera de su turno o envía una jugada inválida | El servidor la rechaza y el estado no cambia. |
| CL-12 | Alguien reutiliza un código de invitación o inventa uno | El servidor lo rechaza. |
| CL-13 | Se pierde la conexión con el invitado a mitad de partida | RF-05: pausa, cuenta atrás de 30 segundos, botones Finalizar partida y Esperar, fin a los 5 minutos según el tipo de partida. |
| CL-14 | Un jugador cierra el juego | Partida con tiempo: si es el anfitrión, la partida termina para los dos sin resultado guardado (D-25); si es el invitado, aplica RF-05. Partida libre: no pasa nada; el rival puede jugar su turno y el movimiento queda pendiente (RF-09b). |
| CL-15 | Se compra una carta con modificador de compra activo y luego se activa otro | Vale solo el último (DR-16). |
| CL-16 | Un campeón queda aturdido en el turno en que su dueño lo puso en juego | Va al descarte de su dueño, como cualquier aturdimiento. |
| CL-17 | El tiempo del turno se agota con una elección pendiente | La elección se descarta y el turno termina (RF-08). |
| CL-18 | El jugador desconectado vuelve durante la pausa | Ver RF-05b: con tiempo, juega el conectado; libre, juega el que volvió. |
| CL-19 | Con el multiplicador en x3, se atacan 2 puntos de combate a un campeón de defensa 5 | Recibe 6 de daño y queda aturdido (DR-06). |
| CL-20 | Las 48 horas de una partida libre vencen con los juegos cerrados | Al abrir la lista de partidas en curso, la partida termina con el último estado sincronizado (RF-09). |
| CL-21 | En una partida libre, un jugador juega su turno con el rival desconectado | El movimiento queda pendiente en su PC y se envía cuando los dos coincidan conectados (RF-09b). |
| CL-22 | El jugador sacrifica una gema de fuego por 3 de combate y quiere deshacerlo | Vuelve a tener la gema en juego y pierde los 3 de combate (RF-28). |
| CL-23 | El jugador juega una carta que roba otra y quiere deshacer la jugada | No puede: robar es un punto sin retorno (DR-50). Solo puede deshacer lo que hizo después del robo. |
| CL-24 | El jugador compra una carta de la fila y quiere deshacer la compra | No puede: salió una carta nueva del mazo de mercado (DR-50). |
| CL-25 | El jugador ataca a un campeón, lo aturde y deshace el ataque | El campeón vuelve a la mesa del rival con el daño que tenía antes, y el combate vuelve a la reserva. |
| CL-26 | El jugador deshace un ataque que había llevado la vida del rival a 0 | No puede: la partida termina al instante (DR-03), así que es un punto sin retorno. |

## 6. Arquitectura

La arquitectura completa está en el ADR 001. Resumen:

### 6.1 Backend (`backend/`, C# puro sin Godot)

- **Motor de reglas** (`Rules/`): carga las cartas desde JSON, guarda el estado de la partida, calcula las jugadas válidas y aplica cada jugada. Determinista, con semilla.
- **DTOs de mensajes** (`Protocol/`): jugadas, eventos, vistas por jugador, invitación y resultado.
- **Servidor de partida** (`Server/`): invitaciones, validación de jugadas, vistas filtradas por jugador y resultado final.
- **Simulador** (`Sim/`): partidas sin interfaz por consola.

### 6.2 Frontend (`frontend/`, Godot 4.7.2 .NET)

- **Cliente:** pantallas de inicio, crear y unirse, mesa de juego, fin de partida e historial. Habla con el servidor solo a través de `IGameConnection`.
- **Adaptador de servidor:** ejecuta el servidor de partida dentro del juego del anfitrión o en modo `--headless`, y traduce ENet a llamadas a `backend/Server/`.
- **Presentación de cartas:** arte provisional detrás de `ICardRenderer`.
- **Récords locales** en `user://`.

## 7. Modelo de datos

Modelo conceptual. Los nombres exactos y el esquema JSON los fija el Arquitecto en el contrato (DA-05).

| Entidad | Contenido |
|---|---|
| Definición de carta | Identificador, nombre, facción (o ninguna), tipo (acción, objeto, campeón), si es guardia, coste, defensa, subtipos, copias en el mercado y habilidades. |
| Habilidad | Disparador (al jugar, gasto, aliado de facción, sacrificio), condiciones, lista de efectos y elecciones que pide. |
| Efecto | Una operación del motor (ganar oro, combate o vida, robar, descartar, aturdir, preparar, sacrificar, cambiar adónde va una compra, etc.) con su selector de objetivo. |
| Instancia de carta | Identificador único en la partida y referencia a su definición. Para campeones: preparado o gastado, y daño recibido este turno. |
| Jugador | Identificador, nombre, equipo, vida actual y vida inicial, zonas (mazo, mano, descarte, en juego), reservas de oro y combate, aliados ya usados este turno, descartes pendientes, modificador de compra activo. |
| Mercado | Mazo de mercado, fila (de largo configurable), pila de gemas de fuego y pila de sacrificio. |
| Configuración de partida | Tipo de partida (con tiempo o libre) y límite por turno, largo de la fila, mazo y vida inicial por jugador, poderes por jugador (vacíos en el MVP), turno de inicio de la fatiga y su daño, versión de los datos de cartas. |
| Estado de partida | Configuración, jugadores, mercado, número de turno, jugador activo, fase, elección pendiente, multiplicador de daño y turno en que se agotó el mercado, estado del generador aleatorio. Serializable. Vive en `backend/Rules/` y no contiene relojes. |
| Sesión de partida | Lo que maneja el servidor de partida (`backend/Server/`) y no el motor: fecha de creación (para las 48 horas), tiempo restante del turno, estado de conexión de cada jugador, pausa y su cuenta atrás, invitaciones y credenciales para volver a unirse. También se guarda y se restaura en la partida libre. |
| Jugada (intención) | Lo que envía el cliente: jugar carta, usar habilidad, comprar, atacar, elegir, deshacer, terminar turno, rendirse. |
| Evento | Lo que pasó como consecuencia de una jugada, para el registro, la repetición y la animación. Indica si es un punto sin retorno. |
| Registro del turno | Secuencia ordenada de eventos de un turno (RF-27). Es lo que se envía al rival en la partida libre y lo que se repite. |
| Historial para deshacer | Copias del estado desde el último punto sin retorno del turno. Se vacía en cada punto sin retorno y al terminar el turno (DR-50). |
| Vista de jugador | Lo que un jugador puede ver del estado (DR-40, DR-41) y sus jugadas válidas. |
| Resultado de partida | Ver RF-31 y ADR 001, sección 3.11. |

## 8. API (mensajes entre cliente y servidor)

Resumen de operaciones. El detalle y el formato viven en `contract/` (DA-05).

| Dirección | Mensaje | Para qué |
|---|---|---|
| Cliente → servidor | Unirse | Primer mensaje del invitado, con el token. |
| Cliente → servidor | Jugada | Una de las intenciones de la sección 7. |
| Servidor → cliente | Unión aceptada o rechazada | Respuesta a Unirse. |
| Servidor → cliente | Partida iniciada | Vista inicial del jugador. |
| Servidor → cliente | Eventos y vista nueva | Después de cada jugada aceptada, a los dos jugadores, cada uno con su vista. |
| Servidor → cliente | Jugada rechazada | Motivo del rechazo, de una lista cerrada de errores. |
| Servidor → cliente | Elección pedida | Opciones válidas cuando un efecto requiere elegir. |
| Servidor → cliente | Partida terminada | Resultado de la partida. |
| Servidor → cliente | Rival desconectado o reconectado | Estado de la conexión del otro jugador. |
| Servidor → cliente | Acción deshecha | Qué eventos se deshicieron y la vista nueva, a los dos jugadores. |
| Servidor → cliente | Registro del turno | La secuencia exacta del turno terminado, para la repetición. |
| Juego → juego (partida libre) | Turno del rival | El registro del turno, según DO-12. |

## 9. Estrategia de tests

| Capa | Qué se prueba | Herramienta |
|---|---|---|
| Motor de reglas | Cada DR y cada CL. Una prueba por carta del set base con su efecto. Determinismo y guardar/restaurar. | xUnit |
| Servidor de partida | Validación de jugadas, rechazo sin cambio de estado, vistas filtradas, invitaciones de un solo uso, resultado. | xUnit |
| DTOs | Ida y vuelta a JSON de cada mensaje. | xUnit |
| Aislamiento | `backend/` sin Godot; sin azar sin semilla ni reloj en `backend/Rules/` (ADR 001, sección 5). | xUnit y chequeos de CI |
| Cliente | Que la mesa muestre la vista recibida y envíe las jugadas correctas, contra un servidor falso. | Herramienta de pruebas de Godot (a fijar en la base de tests) |
| E2E | Un anfitrión y un invitado juegan una partida corta con semilla fija hasta el final. | A fijar en la base de tests |
| Simulación | Miles de partidas IA básica contra IA básica con semillas distintas, sin errores ni bloqueos. | Simulador con la IA de RF-42 |

## 10. Decisiones

### 10.1 Decisiones tomadas

| ID | Decisión | Motivo |
|---|---|---|
| D-01 | Stack: Godot 4.7.2 .NET, C#, .NET 10. | ADR 001. |
| D-02 | El anfitrión hace de servidor; se une con código de invitación por ENet con DTLS. | ADR 001, secciones 3.5 y 3.6. Sin coste de alojamiento. |
| D-03 | MVP con mazo inicial genérico y 50 de vida. Las clases van en la siguiente etapa. | Decisión del humano: más simple de construir y equilibrar. |
| D-04 | Fila de mercado de 5 cartas, configurable. | Decisión del humano. |
| D-05 | Del juego digital entran en el MVP: tope de vida (D1), fatiga (D2), descarte en el turno propio (D3), habilidades automáticas (D4), un solo modificador de compra (D5), confirmación automática de la única opción (D7) y avisos antes de terminar el turno (D9). | Son los cambios de reglas y comodidades que no dependen de clases ni de deshacer. |
| D-06 | Queda fuera del MVP: arco y flechas (D6, son del Ranger). El temporizador (D8) entra con otra forma (D-09) y deshacer (D10) también entra (D-29). | D6 no aplica sin clases. |
| D-07 | Récords en local; API central en Vercel más adelante. | ADR 001, sección 3.11. |
| D-08 | Nombres provisionales en español para las clases futuras: el Clérigo, el Guerrero, el Explorador, el Ladrón y el Mago. | Decisión del humano. |
| D-09 | Dos tipos de partida: con tiempo por turno (40 s, 1 min o 3 min) o libre (sin límite por turno, máximo 48 horas). Reemplaza la DO-02 original. | Decisión del humano (RF-07 a RF-09). |
| D-10 | IA básica: juega todo y compra la carta más cara que pueda pagar (RF-42). | Decisión del humano. |
| D-11 | Mercado agotado: multiplicador de daño x2 y después x3 (DR-05, DR-06). | Decisión del humano; detalle en D-19. |
| D-12 | Desconexión: pierde el turno, pausa, 30 segundos para elegir, fin a los 5 minutos (RF-05, RF-05b). | Decisión del humano; resultado en D-16 y D-23. |
| D-13 | Todo el juego en español, incluidas las cartas. | Decisión del humano. |
| D-14 | Nombre del jugador pedido una vez y guardado en local; la nube se evalúa con la API de récords. | Decisión del humano. |
| D-15 | El servidor sortea quién empieza. | Decisión del humano. |
| D-16 | En una partida con tiempo, si se finaliza por desconexión o pasan los 5 minutos de pausa, gana el jugador que sigue conectado; el récord lo marca como abandono del rival (RF-05). La partida libre no tiene pausa ni abandono por desconexión. | Decisión del humano. |
| D-17 | La fatiga del turno 40 y el multiplicador por mercado agotado conviven: el multiplicador también se aplica al daño de fatiga. | Decisión del humano. |
| D-18 | Fatiga: 1 de daño por turno desde el turno 40, sin aumentar (DR-04). | Decisión del humano. |
| D-19 | Multiplicador: x2 en el turno en que se agota el mercado, x3 desde el turno siguiente, y se queda en x3 (DR-05). | Decisión del humano. |
| D-20 | Partida libre: gana el que tiene más vida a las 48 horas; empate con la misma vida (RF-09). | Decisión del humano. |
| D-21 | Partida libre sin límite por turno ni pausa: cada uno juega cuando quiere, el movimiento se envía al rival al terminar el turno y los dos sincronizan el estado (RF-09b). Las notificaciones van con la nube. | Decisión del humano. La implementación está en DO-12. |
| D-22 | Se puede jugar contra la IA básica (RF-43). | Decisión del humano. |
| D-23 | Si la cuenta atrás de 30 segundos termina sin respuesta, cuenta como Esperar. | Decisión del humano. |
| D-24 | Las habilidades de sacrificio siempre son manuales; las de gasto y aliado sin elección son automáticas (RF-22). | Corrección de la revisión: el sacrificio hace perder la carta. |
| D-25 | Si el anfitrión cierra el juego en una partida con tiempo, la partida termina sin resultado guardado (CL-14). | Decisión del humano. |
| D-26 | La IA desempata compras del mismo coste por la carta más a la izquierda de la fila (RF-42). | Decisión del humano. |
| D-27 | La partida libre sincroniza enviando el registro exacto del turno; la mano y el mazo no salen del PC de cada jugador (RF-09b). | Decisión del humano. |
| D-28 | Se guarda la secuencia exacta de cada turno y el rival la puede ver repetida (RF-27, RF-27b). | Decisión del humano. |
| D-29 | Deshacer entra en el MVP, hasta el último punto sin retorno: comprar de la fila, robar, revelar, barajar o usar el azar (RF-28, DR-50 a DR-53). Reemplaza la exclusión de D10 en D-06. | Decisión del humano. Supuestos de la sesión: comprar una gema de fuego se puede deshacer (DR-51); deshacer no devuelve el tiempo del turno. |

### 10.2 Decisiones abiertas

| ID | Decisión | Opciones | Quién decide |
|---|---|---|---|
| DO-01 | ~~Fatiga~~ | Resuelta: D-18. | — |
| DO-02 | ~~Temporizador~~ | Resuelta: D-09. | — |
| DO-03 | ~~IA básica~~ | Resuelta: D-10, D-22 y RF-42. | — |
| DO-04 | Momento del descarte forzado | D3 dice "al comienzo de tu turno". Falta confirmar si el jugador descarta antes de jugar nada y si puede ver primero su mano. Hay además una contradicción con la regla física (petición a Negocio en `docs/03-tareas.md`). | Negocio |
| DO-05 | ~~Multiplicador por mercado agotado~~ | Resuelta: D-17 y D-19. | — |
| DO-06 | ~~Primer jugador~~ | Resuelta: D-15. | — |
| DO-07 | ~~Resultado de la desconexión~~ | Resuelta: D-16 y D-23. | — |
| DO-08 | ~~Idioma de las cartas~~ | Resuelta: D-13. Los nombres en español de las cartas los propone Negocio en T-005. | — |
| DO-09 | ~~Nombre del jugador~~ | Resuelta: D-14. | — |
| DO-10 | ~~Partida libre con el anfitrión como servidor~~ | Resuelta: D-21. | — |
| DO-11 | ~~Fin de la partida libre~~ | Resuelta: D-20. | — |
| DO-12 | Implementación de la sincronización de la partida libre | El humano decidió el qué (D-27). Falta el cómo, propuesta: cada juego guarda su copia del estado y ejecuta el motor; al terminar el turno envía el registro del turno y el otro lo aplica. Cada jugador baraja su propio mazo en su PC (la mano y el mazo no salen de él); el mercado usa una semilla compartida. Sin nube, los movimientos solo viajan con los dos juegos abiertos. Costes: el rival no puede comprobar que los robos del otro fueron honestos (un juego modificado podría hacer trampa), y hay que detectar si las dos copias dejan de coincidir. Ventaja: en la nube basta un buzón de movimientos con avisos, que sí puede ir en Vercel. Alternativa: la partida libre también con el anfitrión como servidor, solo jugable con el anfitrión conectado. Requiere un ADR nuevo o enmendar el ADR 001 (opción C, hoy descartada). | Humano, con el Arquitecto |

## 11. Backlog (fuera del MVP)

En orden aproximado de prioridad:

1. Clases de personaje con su mazo, vida y poderes (D-08).
2. 2 contra 2 (modo Hydra: 75 de vida compartida, turno de equipo).
3. 4 contra jefe (reglas de los mazos de jefe).
4. IA más inteligente que la básica, para jugar y para que el simulador mida mejor el equilibrio.
5. Nube para la partida libre: notificaciones de "tu rival jugó" y entrega de movimientos sin coincidir conectados. Si DO-12 se resuelve con sincronización entre los juegos, basta un buzón de movimientos (puede ir en Vercel); si no, hace falta un servidor de partidas (ASP.NET Core en un VPS, DF-02), porque Vercel no ejecuta .NET.
6. Cartas nuevas y cambios de equilibrio, medidos con el simulador.
7. API central de récords en Vercel y resultado firmado (DF-01, DF-03).
8. Unirse con un enlace o con Steam (DF-04).
9. Base de datos en la nube para el nombre y los récords del jugador (con la API de récords).
10. Arte definitivo.
