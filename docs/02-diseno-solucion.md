# 02 - Diseño de la solución

Estado: v2.2 (T-007b). Agrega la reproducción de turnos de la partida libre (D-70), confirma D-67 y registra D-71 a D-73. Base v2.1 (T-007, parte 2), que incorpora las decisiones del humano de T-005 (H-1 a H-13, I-1 a I-5 y las propuestas P-NN aprobadas de `docs/negocio/criterios/huecos-de-reglas.md`), cierra DO-04 y DO-12 (ADR 002) y, en la parte 2, DO-13 a DO-15 y el formato del contrato (`contract/`, D-55 a D-69). Las decisiones abiertas están en la sección 10.2. Dueño: el Arquitecto (sección 3 del pipeline); los cambios de comportamiento necesitan el visto bueno de Negocio y del humano.

Fuentes: `docs/negocio/hero-realms-referencia.md` (reglas y cartas del juego físico), `docs/negocio/hero-realms-digital-vs-fisico.md` (cambios del juego digital, D1 a D11), `docs/negocio/criterios/` (criterios de aceptación y decisiones H-N, I-N y P-NN), `docs/negocio/nombres-de-cartas.md`, `docs/negocio/cartas-orden-importa.md`, `docs/adr/001-stack-y-arquitectura.md` (stack y arquitectura) y `docs/adr/002-sincronizacion-partida-libre.md` (partida libre).

## 1. Visión y alcance

Un clon de Hero Realms para PC, hecho en Godot y C#, para jugar con amigos en línea y servir de base para equilibrar el juego y ampliarlo (cartas nuevas, 2 contra 2, 4 contra jefe).

**El MVP es una partida 1 contra 1**: en línea entre dos humanos, o en el mismo PC contra una IA básica. Incluye:

- Las reglas del juego físico, los cambios del juego digital D1 a D5, D7 y D9 (ver D-05 en la sección 10.1) y las reglas propias del turno decididas por el humano (D-30 a D-49).
- Las 80 cartas del mercado del set base, las gemas de fuego y el mazo inicial genérico (7 Oro, Rubí, Daga, Espada corta, 50 de vida).
- Fila de mercado de 5 cartas.
- El jugador que crea la partida hace de servidor y el otro se une con un código de invitación.
- Partidas con tiempo por turno o libres (sin límite por turno, máximo 48 horas, cada uno juega cuando quiere).
- Una IA básica para jugar contra ella y para el simulador.
- Arte provisional dibujado por código.
- Récords guardados en local.
- Todo en español, incluidos los nombres de cartas y facciones (`docs/negocio/nombres-de-cartas.md`).
- Registro exacto de cada turno, repetición del turno del rival y deshacer hasta el último punto sin retorno.

**Fuera del MVP** (sección 11): clases de personaje, niveles, 2 contra 2, jefes, API de récords, Steam.

**Facciones:** Imperio (Imperial), Gremio (Guild), Necros (Necros) y Salvajes (Wild). En este documento se usan los nombres en español; el nombre en inglés queda como identificador interno en los datos (RNF-07).

## 2. Requisitos funcionales (RF)

### 2.1 Partida en línea

| ID | Requisito |
|---|---|
| RF-01 | Un jugador puede **crear una partida** como anfitrión. El juego muestra un código de invitación que el anfitrión puede copiar. |
| RF-02 | Otro jugador puede **unirse** pegando el código de invitación. Si el código es válido y la partida tiene lugar, entra; si no, ve un mensaje de error claro. |
| RF-03 | Cuando están los dos jugadores, la partida empieza sola. Antes de empezar, cada jugador ve el nombre del otro. |
| RF-04 | El servidor de partida puede arrancar **sin pantalla** (`--headless`). El tipo de partida y el límite por turno se pasan como argumentos de arranque. Muestra por consola dos códigos de invitación, uno por jugador. |
| RF-05 | **Desconexión.** Si un jugador pierde la conexión, el otro ve un aviso al momento. Mientras el desconectado no sea el jugador activo, la partida sigue: el conectado termina su turno con normalidad. Esta regla vale **solo para partidas con tiempo**. Cuando le toca al desconectado, su temporizador corre y al agotarse pierde el turno (RF-08). Después la partida **se pausa**: nadie puede jugar. Al jugador conectado le aparece una cuenta atrás de 30 segundos con dos botones, **Finalizar partida** y **Esperar**. Si no elige nada en los 30 segundos, cuenta como Esperar (D-23). Mientras espera, el botón **Finalizar partida** sigue visible. Los 5 minutos cuentan desde el inicio de la pausa. Si el conectado pulsa Finalizar partida o pasan los 5 minutos, la partida termina y gana el conectado por abandono del rival (D-16). En una **partida libre** no hay pausa ni cuenta atrás: ver RF-09b. |
| RF-05b | **Reconexión durante la pausa** (partida con tiempo). Si el desconectado vuelve antes del final, usando la credencial de reconexión que recibió al unirse (D-54), la partida sigue con el turno del jugador conectado; el turno perdido no se recupera. Ese turno empieza con su límite completo: la pausa no descuenta tiempo (P-13, D-47). |
| RF-06 | Un jugador puede **rendirse** en cualquier momento de la partida, también durante el turno del rival y con una elección pendiente (P-18, D-49). Rendirse no es una jugada del juego: no cambia el estado del turno en curso. Pierde y la partida termina. En una partida libre, la rendición viaja al juego del rival como movimiento pendiente y cuenta como rendición aunque se entregue después de las 48 horas (D-58). |
| RF-07 | **Tipo de partida.** Al crear la partida, el anfitrión elige: **con tiempo**, con un límite por turno de 40 segundos, 1 minuto o 3 minutos; o **libre**, sin límite por turno y con una duración máxima de 48 horas desde la creación. Los dos jugadores ven el tipo de partida y, si hay límite, el tiempo que le queda al jugador activo. |
| RF-08 | **Tiempo agotado.** En una partida con tiempo, si el jugador activo agota su tiempo, pierde el turno: se aplican la fase de descarte y la de robo como si hubiera terminado el turno, sin resolver lo pendiente (D-42). Las cartas que quedan en la mano van al descarte en la fase de descarte (P-17). Los descartes pendientes se anulan y no pasan al turno siguiente. Una elección pendiente se descarta sin efecto, pero lo ya pagado para activarla no se devuelve: un campeón cuyo gasto se activó queda gastado hasta que la fase de descarte lo prepara (P-06). El turno perdido cuenta como turno (DR-07). |
| RF-09 | **Límite de 48 horas.** En una partida libre, al cumplirse 48 horas desde la creación la partida termina y gana el jugador con más vida. Con la misma vida, es empate. Si las 48 horas vencen con los juegos cerrados, se aplica esta regla con el último estado sincronizado en cuanto cualquiera de los dos abre la lista de partidas en curso. Un turno que no se entregó al juego del rival antes del límite no cuenta, aunque se haya jugado antes: los dos juegos calculan el resultado con el último estado que tienen los dos (P-14, D-48). Cómo se decide si un turno se entregó a tiempo está en el ADR 002. |
| RF-09b | **Partida libre.** No hay límite por turno, pausa ni cuenta atrás: cada jugador juega su turno cuando quiere, aunque el rival no esté conectado. Al terminar el turno, se envía al juego del rival el registro exacto del turno (RF-27): cartas jugadas, habilidades, compras, daño hecho a cada objetivo y demás efectos, en orden. La mano y el mazo de cada jugador no salen de su PC: el rival recibe solo lo que se jugó o se reveló. Con eso, los dos sincronizan el estado y el rival puede ver la repetición (RF-27b). Si el rival no está conectado, el movimiento queda pendiente y se envía cuando los dos coincidan conectados. **Las dos copias se desincronizan como mucho una ronda** (D-70): cada juego guarda los registros de los 2 últimos turnos, identificados por número de turno y huella del estado público; al reconectarse o al recibir un turno, los dos comparan el último turno en común y, si coincide, el que va atrás aplica con el motor los turnos que le faltan, con lo que los dos quedan con el mismo estado sin que nadie toque la mano ni el mazo del otro. La partida se guarda en el PC de cada jugador, con los datos de cartas con los que empezó (D-59), y aparece en la lista de **partidas en curso**. Si la dirección del creador cambió, el invitado la puede editar en esa lista (D-60). Las 48 horas cuentan desde la creación aunque los juegos estén cerrados. Si el último turno en común no coincide o el atraso es mayor que una ronda, se usa el respaldo: la copia más nueva pisa a la otra y el registro lo avisa (D-57). La implementación está en el ADR 002 (D-51). Las notificaciones de "tu rival jugó" quedan para la etapa de la nube (backlog). |

### 2.2 Preparación

| ID | Requisito |
|---|---|
| RF-10 | Al empezar, el servidor baraja el mazo de mercado de 80 cartas y pone boca arriba tantas cartas como indique la configuración (5 por defecto). Las 16 gemas de fuego quedan en su pila, siempre visibles. |
| RF-11 | Cada jugador empieza con su mazo inicial y su vida inicial según la configuración. En el MVP, los dos tienen el mazo genérico y 50 de vida. |
| RF-12 | El servidor sortea quién empieza (D-15). El primero roba 3 cartas y el segundo 5. |

### 2.3 Turno

| ID | Requisito |
|---|---|
| RF-20 | **Turnos estrictos (DR-08).** Solo actúa el jugador activo; el rival no puede interrumpir. En su fase principal, el jugador activo puede, en cualquier orden y cuantas veces pueda: jugar una carta de la mano, usar las acciones accionables de sus cartas en juego (RF-22), comprar cartas del mercado o gemas de fuego, y atacar con combate al rival o a sus campeones. Para atacar no puede tener cartas en la mano (DR-36). |
| RF-21 | **Recursos a la vista.** El jugador ve en todo momento su oro y su combate, y todo lo que lista DR-40. El oro disponible y el combate acumulado se calculan solos y se muestran en contadores (H-9). Durante el turno propio, las cartas propias en juego con un gasto sin usar se resaltan, para sugerir usarlo (H-10). Qué cartas resaltar lo dice la vista del jugador (sus jugadas válidas); el cliente no lo calcula (D-37). |
| RF-22 | **Efectos automáticos y acciones accionables.** Los efectos de arriba de una carta (oro, combate, vida, robar, etc.) se aplican solos al jugarla, en el orden escrito (H-3, DR-17). Las habilidades de aliado se aplican solas en cuanto hay en juego otra carta de la misma facción (H-7, DR-12). Si un efecto pide elegir (objetivo, opción "o", efecto opcional "puedes"), se pregunta en ese momento (RF-23). Hay dos clases de **acción accionable**, opcionales y manuales, que el jugador usa en cualquier momento de su fase principal o no usa (H-8): **(a) la acción normal**, el gasto de un campeón (preparar un campeón vuelve a habilitarlo en el mismo turno, H-4); **(b) el autosacrificio**, sacrificar la propia carta (Gema de fuego, Influencia, Palabra de poder, Bomba de fuego, Abundancia, Forma de lobo), sin orden importante y también al final del turno. Ninguna acción accionable se aplica sola, aunque no pida ninguna elección (D-32). |
| RF-23 | **Elecciones:** cuando un efecto pide elegir, el jugador ve solo las opciones válidas. Si hay una sola opción obligatoria, se elige sola (D7). Un efecto opcional se puede rechazar. Mientras una elección está pendiente, el jugador solo puede resolverla o rendirse (DR-18). |
| RF-24 | **Fin de turno:** el jugador lo termina con un botón, que solo está disponible cuando no le quedan cartas en la mano (RF-24b). Si le quedan gastos de campeón sin usar, combate sin gastar o una carta que puede comprar, el juego le avisa y le pide confirmación (D9, I-5). El aviso nunca menciona los autosacrificios: el juego no incita a sacrificar cartas (H-8, D-33). |
| RF-24b | **Jugar toda la mano (H-2).** No se puede terminar el turno con cartas en la mano. El jugador juega sus cartas de a una, en el orden que quiera, o con el botón **Jugar todas**, que las juega en el orden de la mano. Si mientras juega un efecto pide elegir entre más de una opción, el botón espera a que el jugador elija y después sigue. Una carta robada mientras tanto se agrega al final de la mano y también se juega (P-16). "Jugar todas" es una jugada que resuelve el servidor (D-34). El tiempo agotado no juega las cartas que quedan: van al descarte (RF-08, P-17). |
| RF-24c | **Marca "orden importa" (H-13, I-4).** Algunas cartas llevan una marca oculta "orden importa" (sección 7 y `docs/negocio/cartas-orden-importa.md`): las 7 que sacrifican **otra** carta de la mano o del descarte (Toque mortal, La podredumbre, Recompensa oscura, Drenar vida, Lys la Invisible, Krythos señor vampiro y Tyrannor el Devorador). Si al pulsar "Jugar todas" hay en la mano una carta con la marca, el botón no juega ninguna carta, lo dice y resalta las cartas con la marca. Si una carta con la marca entra en la mano mientras el botón juega (por un robo), se detiene en ese momento, sin jugar las cartas que quedan, y la resalta. El botón siempre se ve habilitado. El jugador no ve la marca: ve el resultado. Qué cartas resaltar lo envía el servidor (D-35). |
| RF-25 | Al terminar el turno se aplica la fase de descarte y la de robo (DR-20 y DR-21), y el turno pasa al rival. |
| RF-25b | **Mano visible durante el turno del rival (H-6).** La mano siguiente se roba al terminar el turno propio (RF-25) y su dueño la ve durante el turno del rival. El rival ve solo cuántas cartas tiene (DR-40, DR-41, D-36). |
| RF-26 | **Descarte forzado (D3):** si un efecto obliga al rival a descartar, el rival elige qué carta descartar al comienzo de su propio turno, viendo su mano completa y antes de cualquier otra acción (DR-07, paso 4). |
| RF-27 | **Registro de la jugada.** El servidor guarda la secuencia exacta de lo que pasa en cada turno, en orden: cartas jugadas, habilidades usadas, compras, ataques con el daño hecho a cada objetivo, aturdimientos, sacrificios, descartes y vida ganada o perdida. El juego muestra ese registro a los dos jugadores. Cuando varias habilidades de aliado se habilitan a la vez, el orden en que aparecen en el registro lo fija el contrato y es siempre el mismo (RNF-04); el resultado no depende de él (I-1). |
| RF-27b | **Repetición del turno del rival.** En una partida con tiempo, el jugador ve el turno del rival en vivo, mientras ocurre, y además puede verlo repetido paso a paso cuando el rival lo termina. En una partida libre lo ve repetido al recibir el turno. La repetición sigue el mismo orden en que ocurrió y no muestra las jugadas deshechas (RF-28). |
| RF-28 | **Deshacer.** Durante su turno, el jugador puede deshacer su última acción, y repetir para deshacer varias, hasta el último **punto sin retorno** de su turno (DR-50). Por ejemplo, se puede deshacer jugar una carta, usar una habilidad, un ataque o cualquier sacrificio, sea el de la propia carta o el de otra de la mano o del descarte (H-12). Deshacer devuelve el estado exactamente a como estaba antes de esa acción, incluidos oro, combate, vida y daño de los campeones. Las cartas que jugó el botón "Jugar todas" se deshacen de a una, como si se hubieran jugado a mano (D-56). En una partida con tiempo, deshacer no devuelve el tiempo gastado. |

### 2.4 Fin de partida y récords

| ID | Requisito |
|---|---|
| RF-30 | La partida termina por uno de estos motivos, que forman una lista cerrada: **vida a 0** (DR-03), **rendición** (RF-06), **abandono del rival** (RF-05) o **límite de 48 horas** (RF-09). Los dos jugadores ven el resultado (victoria, derrota o empate) y el motivo. |
| RF-31 | Al terminar, cada jugador guarda en su PC el resultado de la partida: identificador, fechas, jugadores, resultado (ganador o empate), motivo, tipo de partida, configuración y versión de las cartas. |
| RF-32 | El jugador puede ver su **historial**: la lista de los resultados de sus partidas terminadas. Es distinto de la lista de partidas en curso (RF-09b). |

### 2.5 Equilibrio y simulación

| ID | Requisito |
|---|---|
| RF-40 | Los valores de las cartas (coste, defensa, efectos, marca "orden importa") y la configuración de partida (largo de la fila, mazo y vida inicial) se leen de archivos JSON. Cambiarlos no requiere recompilar. |
| RF-41 | El motor de reglas puede jugar una partida completa sin interfaz, a partir de una semilla y una lista de jugadas, y producir siempre el mismo resultado. Base del simulador. |
| RF-42 | **IA básica (D-46).** En su turno juega las cartas en el orden de su mano, sin tener en cuenta la marca "orden importa". Después de cada carta jugada, usa el gasto de cada campeón propio preparado, por orden de entrada en juego. Las cartas robadas se agregan al final de la mano y también se juegan. No usa autosacrificios y rechaza siempre los efectos "puedes sacrificar" (Toque mortal, La podredumbre, Recompensa oscura, Drenar vida y los gastos de Lys, Krythos y Tyrannor); acepta los demás efectos opcionales ("puedes robar", Atraco). Con la mano vacía, compra la carta más cara que pueda pagar con su oro, y repite mientras le alcance; con dos cartas del mismo coste elige la que está más a la izquierda en la fila, y las gemas de fuego van después de las cartas de la fila de su mismo coste. Si una compra va a su mano (Engaño), la juega antes de seguir. Ataca solo con la mano vacía (DR-36): primero a los guardias del rival que pueda aturdir, del de más defensa al de menos; si quedan guardias preparados que no puede aturdir, no ataca y pierde el combate restante; si no quedan, pone todo el combate restante contra el jugador. Ante una elección toma la primera opción válida en el orden que da el servidor. Así es determinista con la misma semilla. |
| RF-43 | **Jugar contra la IA.** Desde el menú se puede empezar una partida contra la IA básica, en el mismo PC y sin red. Usa el mismo servidor de partida en memoria. La IA recibe la misma vista filtrada que un jugador humano, no corre en el cliente y vive en `backend/Ai/` (D-52, ADR 001 enmienda). |

## 3. Reglas de dominio (DR)

Resumen normativo de `hero-realms-referencia.md` con los cambios digitales y las decisiones del humano aplicados. Si una regla de aquí contradice la referencia, manda esta y se corrige la referencia.

### 3.1 Recursos, vida y turno

| ID | Regla |
|---|---|
| DR-01 | El oro y el combate se acumulan en reservas durante la fase principal y se pierden al terminar el turno. |
| DR-02 | La vida ganada se suma al momento, **sin superar la vida inicial del jugador** (tope de vida, D1). Como en el turno propio la vida solo sube, aplicar el tope en cada paso o al final da el mismo resultado (I-1). |
| DR-03 | Un jugador con 0 de vida o menos pierde al instante. Si pasa durante el turno del rival, el turno no sigue. |
| DR-04 | **Fatiga (D2):** a partir del turno 40, al comienzo de su turno el jugador activo recibe 1 de daño directo. Siempre 1, no aumenta. Los turnos se cuentan para la partida entera (turno 1 del primer jugador, turno 2 del segundo, etc.), incluidos los turnos perdidos (DR-07). |
| DR-05 | **Mercado agotado.** El mercado se agota en el momento en que la última carta del mazo de mercado pasa a la fila. Desde ese momento y hasta el final de ese turno, el multiplicador de daño es x2. Desde el comienzo del turno siguiente es x3 y se queda en x3 hasta el final de la partida. Los huecos que se abran después en la fila quedan vacíos. El mazo de mercado no se rehace con la pila de sacrificio. |
| DR-06 | **Cómo se aplica el multiplicador.** Se aplica en el momento de hacer daño, a cada unidad de daño: gastar N de combate contra un jugador o un campeón le hace N × multiplicador de daño, y el daño directo (incluida la fatiga) también se multiplica. Un campeón queda aturdido cuando el daño acumulado en el turno, ya multiplicado, llega a su defensa. El daño hecho antes de que cambie el multiplicador no se recalcula. No afecta al oro, a la vida ganada ni al combate de la reserva. |
| DR-07 | **Comienzo del turno (P-04, P-05, D-41).** En este orden: 1) sube el contador de turno y, si corresponde, el multiplicador pasa a x3 (DR-05); 2) fatiga (DR-04); 3) comprobación de derrota (DR-03); 4) si el jugador tiene descartes pendientes, elige qué cartas descartar viendo su mano completa (la que ya veía durante el turno del rival, RF-25b), antes de cualquier otra acción; 5) fase principal. En una partida con tiempo, el temporizador del turno corre desde el paso 4. Si la fatiga deja al jugador en 0 de vida, pierde y no se le piden los descartes. Un turno perdido por tiempo o por desconexión cuenta como turno: suma para el turno 40, recibe fatiga al empezar y cuenta para el paso de x2 a x3. |
| DR-08 | **Turnos estrictos (H-1, D-30).** Solo el jugador activo envía jugadas. Ningún efecto pide al rival jugar ni elegir durante el turno del otro: lo que le toque elegir (por ejemplo, un descarte forzado) se resuelve al comienzo de su propio turno (DR-07). Rendirse no es una jugada y se permite siempre (RF-06). |

### 3.2 Cartas y habilidades

| ID | Regla |
|---|---|
| DR-10 | Jugar una carta no cuesta nada. Las acciones y los objetos resuelven su habilidad principal al jugarse y van al descarte al final del turno. Los campeones entran preparados y se quedan en juego. |
| DR-11 | **Gasto:** acción accionable manual (RF-22). Solo con el campeón preparado. Lo deja gastado. Se puede usar el mismo turno en que entra. Un efecto de "preparar" permite usarlo de nuevo. |
| DR-12 | **Aliado:** se aplica solo, sin que el jugador lo active, en cuanto hay en juego **otra** carta de la misma facción del mismo jugador, incluidos campeones gastados (H-7). Una vez por turno por carta. El orden en que se jugaron no importa. Si pide elegir, se pregunta en ese momento. |
| DR-13 | **Sacrificio:** la carta va a la pila de sacrificio y su efecto se aplica. Una gema de fuego vuelve a su pila en lugar de ir a la de sacrificio. Una carta sacrificada por otro efecto no activa su propio sacrificio. El **autosacrificio** (sacrificar la propia carta para aplicar su habilidad de sacrificio) es una acción accionable manual (RF-22). Sacrificar **otra** carta de la mano o del descarte es un efecto de la carta que lo pide (Toque mortal, La podredumbre, Recompensa oscura, Drenar vida, Lys, Krythos, Tyrannor). Ningún sacrificio es punto sin retorno (DR-50). |
| DR-14 | "Gastar" un campeón por efecto, o que entre gastado, no activa su habilidad de gasto. |
| DR-15 | Si un efecto no tiene objetivos válidos, se resuelve la parte que se pueda. |
| DR-16 | **Un solo modificador de compra (D5, P-07, D-43):** si varios efectos cambian adónde va la próxima carta comprada, vale solo el último activado. El modificador caduca al final del turno y se consume en la primera compra a la que se aplica. Si el último activado no se aplica a la carta comprada (Soborno y un campeón), la carta va al descarte y el modificador sigue activo para la próxima compra; el anterior no revive. Para Engaño y Rasmus la gema de fuego es una carta; para Soborno no es una acción. |
| DR-17 | **Orden de resolución (H-3, P-01, D-31).** Los efectos de una carta, de un gasto, de un aliado o de un autosacrificio se resuelven en el orden del texto, de arriba abajo, cada uno completo antes del siguiente. Una elección se pide al llegar a su efecto, no antes ni después. Al jugar una carta se resuelven primero sus efectos de arriba y después los aliados que se habiliten por su entrada. |
| DR-18 | **Elección pendiente (P-03, D-40).** Mientras una elección está pendiente, el jugador activo solo puede resolverla o rendirse: no puede jugar otra carta, usar acciones accionables, comprar, atacar, deshacer ni terminar el turno. |
| DR-19 | **Recálculo de cuentas (I-1, P-20, D-38).** Los efectos que cuentan cartas propias en juego (Leva, Cerrar filas, Kraka, Maestro Weyan, Hombre de armas, Chamán lobo, Sacerdote del diezmo) se recalculan cada vez que entra en juego una carta de las que cuentan, también si ya se aplicaron o si el gasto ya se usó. La diferencia se suma a la reserva o a la vida. Vale también para una carta comprada que va a la mano (Engaño) y se juega después. Como esas cuentas solo suben en el turno propio y no se ataca con cartas en la mano (DR-36), el orden de juego no cambia el resultado. |

### 3.3 Mercado

| ID | Regla |
|---|---|
| DR-20 | **Fase de descarte:** se pierden el oro y el combate sobrantes; las acciones y los objetos en juego, y las cartas de la mano, van al descarte; se preparan los campeones propios. |
| DR-21 | **Fase de robo:** se roban 5 cartas. Si el mazo se vacía al robar o revelar, se baraja el descarte como mazo nuevo y se sigue. Si mazo y descarte están vacíos, se roban las que haya. El rebarajado vale para cualquier robo o revelación del turno, no solo la fase de robo, y solo ocurre cuando hay que robar y el mazo está vacío. Las cartas en juego no entran en el mazo nuevo (P-08, D-44). |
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
| DR-35 | Un jugador no puede atacar ni elegir como objetivo de un efecto dañino a sí mismo ni a sus campeones. "Aturde a un campeón objetivo" solo ofrece campeones rivales: no se aturden campeones propios (P-09, D-45). |
| DR-36 | **No se ataca con cartas en la mano (H-11, D-38).** No se puede atacar al rival ni a sus campeones mientras queden cartas en la mano. Comprar sí se puede. Una carta comprada que va a la mano (Engaño) también bloquea el ataque hasta jugarla. Los efectos que aturden sin combate (DR-34) no son ataques y se resuelven al jugar la carta. |

### 3.5 Puntos sin retorno

| ID | Regla |
|---|---|
| DR-50 | Una acción es un **punto sin retorno** si modifica el mazo de un jugador o la tienda, o si usa el azar. A partir de ella no se puede deshacer nada anterior. Son puntos sin retorno: comprar una carta de la fila, **también con el mazo de mercado vacío** (P-10 invertida, D-39); robar o revelar una carta del mazo; barajar el descarte para formar un mazo nuevo; cualquier efecto que use el azar. **Ningún sacrificio es punto sin retorno**, ni el de la propia carta (CL-22) ni el de otra carta de la mano o del descarte (H-12): se puede deshacer mientras no termine el turno y no haya un punto sin retorno posterior. |
| DR-51 | Comprar una gema de fuego no modifica ningún mazo ni la fila, no revela nada y se puede deshacer (decisión anterior del humano, se mantiene con H-12). |
| DR-52 | Terminar el turno y terminar la partida (DR-03) son siempre puntos sin retorno. |
| DR-53 | Deshacer solo afecta a las acciones del jugador activo en su turno. No se pueden deshacer acciones del rival ni de turnos anteriores. |

### 3.6 Información oculta

| ID | Regla |
|---|---|
| DR-40 | Cada jugador ve su mano (también durante el turno del rival, RF-25b), su vida, la del rival, las cartas en juego de los dos, la fila de mercado, la cantidad de cartas de cada mazo y mano, y las pilas de descarte y de sacrificio. |
| DR-41 | Ningún jugador ve en su interfaz la mano del rival, el orden de ningún mazo ni la semilla del azar. Vale también para el anfitrión, aunque su proceso tenga el estado completo en memoria (ADR 001, sección 3.7). En la partida libre, la copia guardada en cada PC no contiene la mano ni el mazo del rival, pero sí el orden del propio mazo y el del mazo de mercado (ADR 002); que un jugador lo lea modificando su juego es un riesgo aceptado. |

## 4. Requisitos no funcionales

| ID | Requisito |
|---|---|
| RNF-01 | **Plataforma:** Windows 10 u 11 de 64 bits. Sin versión web. |
| RNF-02 | **Respuesta:** una jugada válida se refleja en la pantalla de los dos jugadores en menos de 300 ms en una red local o Tailscale. |
| RNF-03 | **Seguridad:** tráfico cifrado con DTLS. Token de invitación de un solo uso, que no aparece en los registros. La credencial de reconexión (D-54) tampoco aparece en los registros. El servidor valida cada jugada. |
| RNF-04 | **Determinismo:** la misma configuración, semilla y jugadas producen siempre el mismo estado. En la partida libre, la misma copia local y el mismo registro de turno producen siempre el mismo estado (ADR 002). |
| RNF-05 | **Simulación:** el motor sin interfaz juega al menos 1.000 partidas por minuto en el PC del humano (objetivo orientativo, se mide cuando exista el simulador). |
| RNF-06 | **Accesibilidad:** facciones distinguibles también por la forma, no solo por el color. Toda acción de arrastre tiene un botón o tecla equivalente. |
| RNF-07 | **Idioma:** todo el juego en español, incluidos los nombres y textos de las cartas y de las facciones (`docs/negocio/nombres-de-cartas.md`, D-50). Los nombres en inglés quedan solo como identificador interno en los datos, para cruzarlos con `hero-realms-referencia.md`. |
| RNF-08 | **Nombre del jugador:** se pide la primera vez que se abre el juego y se guarda en el PC del jugador, junto con un identificador único (UUID) generado en ese momento (D-53). Más adelante se sincroniza con la API de récords. |

## 5. Casos límite

Negocio y Tests parten de esta lista.

| ID | Caso | Comportamiento esperado |
|---|---|---|
| CL-01 | Hay que robar con mazo y descarte vacíos | Se roban las que haya; no es error (DR-21). |
| CL-02 | Se vacía el mazo de mercado | Se activa el multiplicador de daño y los huecos siguientes quedan vacíos (DR-05, D-19). |
| CL-03 | Se acaban las 16 gemas de fuego | No se pueden comprar más hasta que alguna vuelva por sacrificio (DR-13). |
| CL-04 | Un efecto obliga a descartar y el rival no tiene cartas en la mano | No pasa nada. |
| CL-05 | Dos efectos de descarte sobre el mismo rival en un turno | El rival descarta las dos cartas al comienzo de su turno (D3, DR-07). |
| CL-06 | Un efecto pide un objetivo y no hay ninguno válido | Se aplica el resto del efecto (DR-15). |
| CL-07 | El rival llega a 0 de vida a mitad del turno | La partida termina al instante; las habilidades pendientes no se resuelven. |
| CL-08 | La vida ganada superaría la vida inicial | Queda en la vida inicial (DR-02). |
| CL-09 | Se ataca a un guardia con menos combate que su defensa | Recibe el daño, no queda aturdido y sigue protegiendo. El daño se borra al final del turno. |
| CL-10 | Un efecto prepara un campeón que todavía no usó su gasto | Sigue preparado; el efecto no tiene consecuencia. |
| CL-11 | Un jugador intenta actuar fuera de su turno o envía una jugada inválida | El servidor la rechaza y el estado no cambia (DR-08). |
| CL-12 | Alguien reutiliza un código de invitación o inventa uno | El servidor lo rechaza. |
| CL-13 | Se pierde la conexión con el invitado a mitad de partida | RF-05: pausa, cuenta atrás de 30 segundos, botones Finalizar partida y Esperar, fin a los 5 minutos. Solo en partidas con tiempo. |
| CL-14 | Un jugador cierra el juego | Partida con tiempo: si es el anfitrión, la partida termina para los dos sin resultado guardado (D-25); si es el invitado, aplica RF-05. Partida libre: no pasa nada; el rival puede jugar su turno y el movimiento queda pendiente (RF-09b). |
| CL-15 | Se compra una carta con modificador de compra activo y luego se activa otro | Vale solo el último (DR-16). |
| CL-16 | Un campeón queda aturdido en el turno del rival inmediatamente posterior a su entrada en juego | Va al descarte de su dueño, como cualquier aturdimiento. La forma anterior (aturdido en el mismo turno en que su dueño lo puso en juego) no puede ocurrir en 1 contra 1, porque solo ataca el jugador activo y no puede atacar a sus campeones (DR-08, DR-35); se retoma con 2 contra 2. |
| CL-17 | El tiempo del turno se agota con una elección pendiente | La elección se descarta sin efecto, lo pagado para activarla no se devuelve y el turno termina (RF-08). |
| CL-18 | El jugador desconectado vuelve durante la pausa (partida con tiempo) | Ver RF-05b: juega el conectado y el turno perdido no se recupera. La partida libre no tiene pausa (RF-09b). |
| CL-19 | Con el multiplicador en x3, se atacan 2 puntos de combate a un campeón de defensa 5 | Recibe 6 de daño y queda aturdido (DR-06). |
| CL-20 | Las 48 horas de una partida libre vencen con los juegos cerrados | Al abrir la lista de partidas en curso, la partida termina con el último estado sincronizado (RF-09). |
| CL-21 | En una partida libre, un jugador juega su turno con el rival desconectado | El movimiento queda pendiente en su PC y se envía cuando los dos coincidan conectados (RF-09b). |
| CL-22 | El jugador sacrifica una gema de fuego por 3 de combate y quiere deshacerlo | Vuelve a tener la gema en juego y pierde los 3 de combate (RF-28). |
| CL-23 | El jugador juega una carta que roba otra y quiere deshacer la jugada | No puede: robar es un punto sin retorno (DR-50). Solo puede deshacer lo que hizo después del robo. |
| CL-24 | El jugador compra una carta de la fila y quiere deshacer la compra | No puede: la compra modificó la tienda (DR-50), también si el mazo de mercado estaba vacío y no salió ninguna carta nueva. |
| CL-25 | El jugador ataca a un campeón, lo aturde y deshace el ataque | El campeón vuelve a la mesa del rival con el daño que tenía antes, y el combate vuelve a la reserva. |
| CL-26 | El jugador deshace un ataque que había llevado la vida del rival a 0 | No puede: la partida termina al instante (DR-03), así que es un punto sin retorno. |
| CL-27 | El jugador pulsa "Jugar todas" con una carta con la marca "orden importa" en la mano | No se juega ninguna carta, el juego lo dice y resalta las cartas con la marca (RF-24c). |
| CL-28 | Un jugador intenta atacar con cartas en la mano | El servidor rechaza la jugada y el estado no cambia (DR-36). |
| CL-29 | En una partida libre, el estado público de las dos copias no coincide después de aplicar un turno, o la reproducción de turnos no alcanza (CL-33) | La copia más nueva (mayor número de turno; si empatan, la modificada más tarde; si también, la del creador) pisa a la otra en lo público común, sin bloqueo. Cada jugador conserva su mano y su mazo, con su contenido, su orden y su cantidad: la otra copia nunca los cambia. Una carta propia que estaba a la vista y la copia más nueva no muestra va al final de su descarte; una carta ajena que la copia más nueva pone en las zonas de un jugador se rechaza. El registro de los dos juegos muestra el aviso (D-57, D-67, ADR 002, sección 3.6). |
| CL-30 | En una partida libre, un jugador se rinde con el rival desconectado y la rendición llega después de las 48 horas | Cuenta como rendición: el rival gana por rendición, aunque su juego ya hubiera calculado el resultado por vida (D-58). |
| CL-31 | En una partida libre, un jugador jugó su turno con el rival desconectado y los dos se reconectan | Los dos comparan el último turno en común (el último que tiene el rival) y coincide la huella. El rival aplica con el motor el turno que le falta y los dos quedan con la misma huella, sin aviso de copias distintas. La mano y el mazo de cada uno no cambian (D-70). |
| CL-32 | En una partida libre, una copia va atrás 2 turnos (una ronda), por ejemplo porque volvió a un guardado anterior | Si el último turno en común coincide, aplica los 2 turnos: el del rival como un turno recibido y el propio con su mano, su mazo y su generador. Si su mano o su mazo ya no son los de entonces, se usa el respaldo de CL-29 (D-70). |
| CL-33 | En una partida libre, el último turno en común no coincide, el atraso es de más de una ronda o un turno de la reproducción no es legal | No hay reproducción (o se detiene en el turno que falla, con los anteriores aplicados) y se usa el respaldo de CL-29: gana la copia más nueva (D-70, D-57). Si la reproducción empezó y falla, también por huella final distinta, gana la copia que envió los registros (D-73). |

## 6. Arquitectura

La arquitectura completa está en el ADR 001 (con su enmienda) y la de la partida libre en el ADR 002. Resumen:

### 6.1 Backend (`backend/`, C# puro sin Godot)

- **Motor de reglas** (`Rules/`): carga las cartas desde JSON, guarda el estado de la partida, calcula las jugadas válidas y aplica cada jugada. Determinista, con semilla. Admite un estado con la información propia completa y la del rival parcial (ADR 002).
- **DTOs de mensajes** (`Protocol/`): jugadas, eventos, vistas por jugador, invitación, reconexión, resultado y mensajes entre juegos de la partida libre.
- **Servidor de partida** (`Server/`): invitaciones, credenciales de reconexión, validación de jugadas, vistas filtradas por jugador, relojes, resultado final y la sesión de la partida libre (registro del turno, movimientos pendientes, huella del estado público, límite de 48 horas).
- **IA básica** (`Ai/`): recibe la vista filtrada de un jugador y sus jugadas válidas y devuelve una jugada (RF-42). La usan el servidor de partida (RF-43) y el simulador.
- **Simulador** (`Sim/`): partidas IA contra IA sin interfaz por consola.

### 6.2 Frontend (`frontend/`, Godot 4.7.2 .NET)

- **Cliente:** pantallas de inicio, crear y unirse, mesa de juego, fin de partida, historial y partidas en curso. Habla con el servidor solo a través de `IGameConnection`.
- **Adaptador de servidor:** ejecuta el servidor de partida dentro del juego del anfitrión o en modo `--headless`, y traduce ENet a llamadas a `backend/Server/`. En la partida libre, transporta los mensajes entre los dos juegos (ADR 002).
- **Presentación de cartas:** arte provisional detrás de `ICardRenderer`.
- **Guardado local** en `user://`: récords, identidad del jugador y copias de las partidas libres.

## 7. Modelo de datos

Modelo conceptual. Los nombres exactos y los esquemas JSON están en el contrato v1 (`contract/README.md` y `contract/schemas/`, D-64).

| Entidad | Contenido |
|---|---|
| Definición de carta | Identificador interno (nombre en inglés), nombre en español, facción (Imperio, Gremio, Necros, Salvajes o ninguna), tipo (acción, objeto, campeón), si es guardia, coste, defensa, subtipos, copias en el mercado, habilidades y la marca oculta **"orden importa"** (sí o no; por defecto no; la llevan las 7 cartas de `docs/negocio/cartas-orden-importa.md`, RF-24c). La marca no se envía al cliente. |
| Cartas de prueba | Definiciones con el mismo esquema que solo cargan los tests (por ejemplo PRUEBA-Terremoto y PRUEBA-Emboscada, para DR-14 y DR-33). Van en un archivo aparte que el juego no carga. |
| Habilidad | Disparador (al jugar, gasto, aliado de facción, sacrificio), si es automática o accionable (RF-22), condiciones, lista ordenada de efectos y elecciones que pide. |
| Efecto | Una operación del motor (ganar oro, combate o vida, robar, descartar, aturdir, preparar, sacrificar, cambiar adónde va una compra, etc.) con su selector de objetivo. Los efectos que cuentan cartas en juego se marcan como recalculables (DR-19). |
| Instancia de carta | Identificador único en la partida y referencia a su definición. Para campeones: preparado o gastado, y daño recibido este turno. En la copia local de la partida libre, una carta del rival que no se ve es una instancia sin definición conocida. |
| Jugador | Identificador (UUID local, D-53), nombre, equipo, vida actual y vida inicial, zonas (mazo, mano, descarte, en juego), reservas de oro y combate, aliados ya aplicados este turno, descartes pendientes, modificador de compra activo. |
| Mercado | Mazo de mercado, fila (de largo configurable), pila de gemas de fuego y pila de sacrificio. |
| Configuración de partida | Tipo de partida (con tiempo o libre) y límite por turno, largo de la fila, mazo y vida inicial por jugador, poderes por jugador (vacíos en el MVP), turno de inicio de la fatiga y su daño, versión de los datos de cartas. |
| Estado de partida | Configuración, jugadores, mercado, número de turno, jugador activo, fase, elección pendiente, multiplicador de daño y turno en que se agotó el mercado, estado del generador aleatorio. Serializable. Vive en `backend/Rules/` y no contiene relojes. En la partida libre hay un generador por jugador (su mazo) y uno compartido (el mercado); cada copia local tiene el propio y el compartido (ADR 002). |
| Sesión de partida | Lo que maneja el servidor de partida (`backend/Server/`) y no el motor: fecha de creación (para las 48 horas), tiempo restante del turno, estado de conexión de cada jugador, pausa y su cuenta atrás, invitaciones y credenciales de reconexión. En la partida libre, también los movimientos pendientes, los registros de los 2 últimos turnos con su número y su huella (D-70), el último turno entregado, las huellas del estado público, la fecha de la última modificación de la copia (para decidir cuál es la más nueva, D-57), la dirección del creador (editable, D-60) y el contenido de los datos de cartas de la partida (D-59). |
| Jugada (intención) | Lo que envía el cliente en su turno: jugar carta, **jugar todas**, usar acción accionable (gasto o autosacrificio), comprar, atacar, elegir, confirmar los descartes forzados, deshacer, terminar turno. Rendirse y la decisión de la pausa no son jugadas: son mensajes propios, porque se aceptan fuera del turno (D-69). |
| Evento | Lo que pasó como consecuencia de una jugada, para el registro, la repetición y la animación. Indica si es un punto sin retorno. Los robos del rival solo aparecen como cantidad. |
| Registro del turno | Secuencia ordenada de eventos de un turno (RF-27), sin las jugadas deshechas. Es lo que se envía al rival en la partida libre y lo que se repite. |
| Historial para deshacer | Copias del estado desde el último punto sin retorno del turno. Se vacía en cada punto sin retorno y al terminar el turno (DR-50). |
| Vista de jugador | Lo que un jugador puede ver del estado (DR-40, DR-41), sus jugadas válidas, las cartas a resaltar (gasto disponible, RF-21; cartas con la marca cuando "Jugar todas" se cancela o se detiene, RF-24c) y los avisos de fin de turno (RF-24). |
| Proyección pública | La parte del estado que conocen los dos jugadores, tomada siempre al final de un turno (después de la fase de robo y antes del comienzo del turno siguiente). Su huella se compara en la partida libre (ADR 002). |
| Resultado de partida | Ver RF-31 y ADR 001, sección 3.11. |

## 8. API (mensajes entre cliente y servidor)

Resumen de operaciones. El detalle, el identificador de cada operación, los errores y los ejemplos están en el contrato v1 (`contract/README.md`, secciones 5 y 6).

| Dirección | Mensaje | Para qué |
|---|---|---|
| Cliente → servidor | Unirse | Primer mensaje del invitado, con el token. |
| Cliente → servidor | Volver a unirse | Reconexión con la credencial recibida al unirse (D-54). |
| Cliente → servidor | Jugada | Una de las intenciones de la sección 7, incluida "jugar todas". |
| Servidor → cliente | Unión aceptada o rechazada | Respuesta a Unirse o a Volver a unirse. La aceptación incluye la credencial de reconexión. |
| Servidor → cliente | Partida iniciada | Vista inicial del jugador. |
| Servidor → cliente | Eventos y vista nueva | Después de cada jugada aceptada, a los dos jugadores, cada uno con su vista. |
| Servidor → cliente | Jugar todas cancelada o detenida | Motivo y cartas a resaltar (RF-24c), al jugador activo. |
| Servidor → cliente | Jugada rechazada | Motivo del rechazo, de una lista cerrada de errores. |
| Servidor → cliente | Elección pedida | Opciones válidas cuando un efecto requiere elegir. |
| Servidor → cliente | Partida terminada | Resultado de la partida. |
| Servidor → cliente | Rival desconectado o reconectado | Estado de la conexión del otro jugador. |
| Servidor → cliente | Acción deshecha | Qué eventos se deshicieron y la vista nueva, a los dos jugadores. |
| Servidor → cliente | Registro del turno | La secuencia exacta del turno terminado, para la repetición. |
| Servidor → cliente | Aviso de fin de turno | Lo pendiente al pedir terminar el turno (RF-24); el turno termina cuando el jugador confirma. |
| Servidor → cliente | Pausa y fin de la pausa | Cuenta atrás de 30 segundos y de 5 minutos (RF-05, RF-05b). |
| Cliente → servidor | Rendirse | Mensaje propio, no una jugada: se acepta siempre (RF-06, D-69). |
| Cliente → servidor | Decisión de la pausa | Finalizar partida o Esperar (RF-05). |
| Juego → juego (partida libre) | Creación de la partida | Configuración, aportes a la semilla del mercado y credencial de la partida (ADR 002). |
| Juego → juego (partida libre) | Turno del rival | El registro del turno con lo revelado y la huella del estado público (ADR 002). |
| Juego → juego (partida libre) | Acuse de turno | Confirma la entrega y la huella calculada, o informa que no coincide. |
| Juego → juego (partida libre) | Saludo | Al conectarse: último turno, huella y fecha de cada copia, marcas (número y huella) de los últimos turnos guardados y movimientos pendientes. |
| Juego → juego (partida libre) | Reproducción de turnos | Los registros que le faltan a la copia atrasada desde el último turno en común, como mucho una ronda (D-70). |
| Juego → juego (partida libre) | Acuse de reproducción | Hasta qué turno se aplicó y si la huella coincide; si no, se pasa al respaldo. |
| Juego → juego (partida libre) | Rendición | La rendición como movimiento pendiente (D-58). |
| Juego → juego (partida libre) | Estado de la copia más nueva | La proyección pública que pisa a la otra copia cuando no coinciden (D-57). |

## 9. Estrategia de tests

| Capa | Qué se prueba | Herramienta |
|---|---|---|
| Motor de reglas | Cada DR y cada CL. Una prueba por carta del set base con su efecto. Determinismo y guardar/restaurar. Cartas de prueba para DR-14 y DR-33. | xUnit |
| Servidor de partida | Validación de jugadas, rechazo sin cambio de estado, vistas filtradas, invitaciones de un solo uso, credencial de reconexión, "Jugar todas", resultado. | xUnit |
| Partida libre | Dos copias locales que intercambian turnos llegan a la misma huella; una copia con 1 o 2 turnos de atraso se pone al día por reproducción con la misma huella (CL-31, CL-32); sin turno en común se pasa al respaldo (CL-33); un registro alterado se detecta; movimientos pendientes; límite de 48 horas con un reloj inyectado. | xUnit |
| DTOs | Ida y vuelta a JSON de cada mensaje, contra los ejemplos de `contract/examples/`. Reglas de filtrado que el esquema no comprueba (`contract/README.md`, secciones 9 y 15). | xUnit |
| Contrato | Los esquemas compilan y los ejemplos son válidos. | Job `contract-lint` (validador a fijar, `contract/README.md`, sección 13) |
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
| D-05 | Del juego digital entran en el MVP: tope de vida (D1), fatiga (D2), descarte en el turno propio (D3), habilidades automáticas (D4, que desde D-32 vale solo para los efectos de arriba y los aliados), un solo modificador de compra (D5), confirmación automática de la única opción (D7) y avisos antes de terminar el turno (D9, con el contenido de D-33). | Son los cambios de reglas y comodidades que no dependen de clases. |
| D-06 | Queda fuera del MVP: arco y flechas (D6, son del Ranger). El temporizador (D8) entra con otra forma (D-09) y deshacer (D10) también entra (D-29). | D6 no aplica sin clases. |
| D-07 | Récords en local; API central en Vercel más adelante. | ADR 001, sección 3.11. |
| D-08 | Nombres provisionales en español para las clases futuras: el Clérigo, el Guerrero, el Explorador, el Ladrón y el Mago. | Decisión del humano. |
| D-09 | Dos tipos de partida: con tiempo por turno (40 s, 1 min o 3 min) o libre (sin límite por turno, máximo 48 horas). Reemplaza la DO-02 original. | Decisión del humano (RF-07 a RF-09). |
| D-10 | IA básica: juega todo y compra la carta más cara que pueda pagar (RF-42). Detalle en D-46. | Decisión del humano. |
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
| D-21 | Partida libre sin límite por turno ni pausa: cada uno juega cuando quiere, el movimiento se envía al rival al terminar el turno y los dos sincronizan el estado (RF-09b). Las notificaciones van con la nube. | Decisión del humano. La implementación está en D-51. |
| D-22 | Se puede jugar contra la IA básica (RF-43). | Decisión del humano. |
| D-23 | Si la cuenta atrás de 30 segundos termina sin respuesta, cuenta como Esperar. | Decisión del humano. |
| D-24 | ~~Las habilidades de sacrificio siempre son manuales; las de gasto y aliado sin elección son automáticas (RF-22).~~ Reemplazada por D-32: el gasto pasa a ser manual. | Corrección de la revisión de T-003, corregida después por el humano (H-4, H-8). |
| D-25 | Si el anfitrión cierra el juego en una partida con tiempo, la partida termina sin resultado guardado (CL-14). | Decisión del humano. |
| D-26 | La IA desempata compras del mismo coste por la carta más a la izquierda de la fila (RF-42). | Decisión del humano. |
| D-27 | La partida libre sincroniza enviando el registro exacto del turno; la mano y el mazo no salen del PC de cada jugador (RF-09b). | Decisión del humano. |
| D-28 | Se guarda la secuencia exacta de cada turno y el rival la puede ver repetida (RF-27, RF-27b). | Decisión del humano. |
| D-29 | Deshacer entra en el MVP, hasta el último punto sin retorno (RF-28, DR-50 a DR-53). Reemplaza la exclusión de D10 en D-06. Lo que es punto sin retorno lo precisa D-39. | Decisión del humano, incluidos que comprar una gema de fuego se puede deshacer (DR-51) y que deshacer no devuelve el tiempo del turno. |
| D-30 | Turnos estrictos: solo actúa el jugador activo y el rival no puede interrumpir (RF-20, DR-08). | Decisión del humano (H-1). |
| D-31 | Los efectos de arriba de una carta se aplican solos al jugarla, en el orden escrito; los efectos de gasto, aliado y autosacrificio también se resuelven en el orden del texto, y una elección se pide al llegar a su efecto (RF-22, DR-17). | Decisión del humano (H-3) y propuesta P-01 aprobada. |
| D-32 | Los aliados se aplican solos. El gasto de un campeón y el autosacrificio son acciones accionables, opcionales y manuales; preparar un campeón vuelve a habilitar su gasto (RF-22, DR-11 a DR-13). Reemplaza D-24. | Decisiones del humano H-4, H-7 y H-8. |
| D-33 | El aviso de fin de turno recuerda los gastos sin usar, el combate sin gastar y las cartas que se pueden comprar; nunca los autosacrificios (RF-24). | Decisión del humano (H-8) e interpretación I-5 aprobada. |
| D-34 | Se juegan todas las cartas de la mano antes de terminar el turno, de a una o con "Jugar todas", que juega en el orden de la mano, espera las elecciones y juega también las cartas robadas. Es una jugada que resuelve el servidor (RF-24b). | Decisión del humano (H-2) y P-16 aprobada. Que sea una jugada del servidor lo decide el Arquitecto, para no calcular reglas en el cliente (ADR 001, regla 2). |
| D-35 | Marca oculta "orden importa" solo en las 7 cartas que sacrifican otra carta. "Jugar todas" no juega nada si hay una en la mano y se detiene si entra una; las resalta (RF-24c). Las demás cartas, incluidos los autosacrificios y Gema de fuego, van sin marca. La marca no se envía al cliente: el servidor envía qué cartas resaltar. | Decisión del humano (H-13, reemplaza H-5) e interpretaciones I-2 e I-4 aprobadas. |
| D-36 | La mano siguiente se roba al terminar el turno propio y su dueño la ve durante el turno del rival; el rival ve solo la cantidad (RF-25b). | Decisión del humano (H-6). |
| D-37 | Oro y combate en contadores; cartas con gasto disponible resaltadas, según la vista que envía el servidor (RF-21). | Decisiones del humano H-9 y H-10. |
| D-38 | No se ataca con cartas en la mano, incluida una comprada que vuelve a la mano (DR-36). Los efectos que cuentan cartas propias en juego se recalculan cada vez que entra una que cuentan (DR-19). | Decisión del humano (H-11), interpretación I-1 y P-20 aprobadas. |
| D-39 | Ningún sacrificio es punto sin retorno. Comprar de la fila sí lo es, también con el mazo de mercado vacío. Comprar una gema de fuego se sigue pudiendo deshacer (DR-50, DR-51). | Decisión del humano (H-12 cambiada en el cierre de T-005), P-10 invertida e I-3 aprobada. P-19 queda retirada. |
| D-40 | Con una elección pendiente solo se puede resolverla o rendirse (DR-18). | P-03 aprobada. |
| D-41 | Orden del comienzo del turno: contador y multiplicador, fatiga, derrota, descartes pendientes viendo la mano, fase principal; el temporizador corre desde los descartes. El turno perdido cuenta (DR-07). Cierra DO-04. | P-04 y P-05 aprobadas. |
| D-42 | Con el tiempo agotado, la mano va al descarte, los descartes pendientes y la elección pendiente se anulan y lo pagado no se devuelve (RF-08). | P-06 y P-17 aprobadas. |
| D-43 | El modificador de compra caduca al final del turno, se consume en la primera compra a la que se aplica y, si no se aplica, sigue activo sin revivir el anterior (DR-16). | P-07 aprobada. |
| D-44 | El rebarajado vale para cualquier robo o revelación y solo cuando hace falta; las cartas en juego no entran (DR-21). | P-08 aprobada. |
| D-45 | No se aturden campeones propios (DR-35). | P-09 aprobada. |
| D-46 | Orden de jugadas de la IA básica, rechazo de los "puedes sacrificar" y no atacar si quedan guardias que no puede aturdir (RF-42). | P-11, P-12 y P-15 aprobadas. |
| D-47 | El turno del jugador conectado empieza con su límite completo al terminar la pausa (RF-05b). | P-13 aprobada. |
| D-48 | En la partida libre, un turno no entregado antes de las 48 horas no cuenta (RF-09). | P-14 aprobada. |
| D-49 | Rendirse se permite en cualquier momento, también en el turno del rival (RF-06). | P-18 aprobada. |
| D-50 | Nombres en español de cartas y facciones según `docs/negocio/nombres-de-cartas.md`: Imperio, Gremio, Necros, Salvajes; Gold se llama Oro (RNF-07). | Aprobado por el humano en el cierre de T-005. |
| D-51 | Sincronización de la partida libre según el ADR 002: cada juego guarda su copia y ejecuta el motor, se envía el registro del turno con lo revelado, mazos barajados en cada PC, mercado con semilla compartida y huella del estado público tras cada turno. Cierra DO-12. | D-21, D-27 y RF-09b del humano; mecanismo del Arquitecto (ADR 002, aceptado: D-55). |
| D-52 | La IA básica vive en `backend/Ai/`, fuera del cliente; recibe la vista filtrada y las jugadas válidas, y la usan el servidor de partida y el simulador (RF-43). | Petición de la revisión de T-003; ADR 001, enmienda. |
| D-53 | Identidad del jugador: UUID generado en el primer arranque y guardado en `user://` con el nombre (RNF-08). Cierra DA-10. | D-14 del humano; ADR 001, enmienda. |
| D-54 | Credencial de reconexión: el servidor la entrega al aceptar la unión; vale solo para esa partida y ese asiento, hasta que la partida termina (RF-05b). Cierra DA-09. | ADR 001, enmienda. El plazo y el resultado del abandono ya los fijan RF-05 y D-16. |
| D-55 | El ADR 002 (sincronización de la partida libre) pasa a aceptado. | Aprobado por el humano en T-007, parte 2. |
| D-56 | Deshacer después de "Jugar todas" quita las cartas de a una: cada carta jugada por el botón es una acción (RF-28). Los robos durante el botón siguen siendo puntos sin retorno. Cierra DO-13. | Decisión del humano, igual a la propuesta del Arquitecto. |
| D-57 | Si las copias de una partida libre no coinciden, la copia más nueva pisa a la otra, sin bloqueo. Más nueva: mayor número de turno; si empatan, la de fecha y hora de última modificación más reciente. La huella sigue detectando la diferencia y el registro de los dos juegos lo avisa (CL-29, ADR 002, sección 3.6). Cierra DO-14. | Decisión del humano; reemplaza la propuesta del Arquitecto (bloquear y terminar sin resultado). |
| D-58 | En la partida libre, una rendición no entregada antes de las 48 horas cuenta como rendición (RF-06, CL-30). Cierra DO-15. | Decisión del humano. Si el que se rinde no vuelve a conectarse, los dos récords pueden diferir (riesgo aceptado, ADR 002, sección 3.9). |
| D-59 | Cada partida libre guarda en su copia local los datos de cartas con los que empezó y los usa hasta terminar, aunque el juego se actualice. Cierra DA2-02. | Decisión del humano. |
| D-60 | El anfitrión escribe o pega la dirección (IP pública o de Tailscale) en la invitación; el juego no consulta servicios externos. En la partida libre, el invitado puede editar la dirección guardada del creador si cambió. Cierra DA-11 y DA2-01. | Decisión del humano. |
| D-61 | Los JSON de cartas los edita el agente Backend en el MVP. Una carpeta de equilibrio con Negocio como dueño queda como decisión futura (DF-07 del ADR 001). Cierra DA-07. | Decisión del humano. |
| D-62 | `global.json` mantiene `rollForward: latestPatch`: excepción aceptada a las versiones exactas, solo para el .NET SDK. | Decisión del humano (ADR 001, sección 3.1). |
| D-63 | Sin firma digital de los turnos de la partida libre en el MVP. Queda como decisión futura (DF-06 del ADR 001; ECDSA incluido en .NET). | Decisión del humano: entre amigos no aporta y la firma prueba quién envía, no que el turno sea honesto. |
| D-64 | Contrato v1 en JSON Schema 2020-12: un archivo por grupo de mensajes o documento, tipos comunes por `$ref`, ejemplos validados en CI. Cierra DA-05. | Decisión del Arquitecto (`contract/README.md`, sección 2). Falta el job `contract-lint`. |
| D-65 | Errores en un formato único inspirado en RFC 9457 (`code`, `title`, `detail`) con lista cerrada de códigos en el contrato. | Decisión del Arquitecto (`contract/README.md`, sección 6). |
| D-66 | Identificadores del contrato (campos, valores, operaciones, códigos de error, identificadores de carta) en inglés y sin tildes; todo lo que ve el jugador, en español (RNF-07). | Decisión del Arquitecto: los identificadores de carta ya eran los nombres en inglés y así siguen las convenciones de C#. |
| D-67 | Complemento técnico de D-57: si las dos copias empatan también en fecha y hora, gana la del creador. La copia ganadora manda solo en lo público común (mercado, vidas, turno, fase, multiplicador, reservas, cartas en juego y pilas públicas). La mano y el mazo de cada jugador (contenido, orden y cantidad) los decide siempre su dueño. Las cartas propias que estaban a la vista y la copia ganadora no muestra van al final del descarte del dueño; las instancias que el dueño no reconoce como suyas se rechazan y quedan en el aviso `copiesDiverged`. El dueño envía sus cantidades y sus correcciones y la copia ganadora las aplica. | Decisión del Arquitecto para que D-57 sea determinista y no exponga información oculta (`contract/README.md`, sección 10.5), corregida en la revisión de T-007: la versión anterior movía cartas entre la mano y el mazo del que perdía. Confirmada por el humano en T-007b. Desde D-70 es parte del respaldo. |
| D-68 | El primer mensaje del invitado (unirse) tiene que llegar en 10 segundos; si no, el servidor cierra la conexión con `join-timeout`. | Decisión del Arquitecto: el ADR 001 dejaba el plazo al contrato (CA-006). |
| D-69 | Rendirse y la decisión de la pausa son mensajes propios, no jugadas, porque se aceptan fuera del turno propio. Terminar el turno con algo pendiente tiene dos pasos: el servidor avisa y el jugador confirma (RF-24). | Decisión del Arquitecto, sobre RF-06 y RF-24. |
| D-70 | Partida libre: las copias se desincronizan como mucho una ronda. Mecanismo principal, la **reproducción de turnos**: cada juego guarda los registros de los 2 últimos turnos con su número y su huella; al reconectarse y al recibir un turno fuera de orden se compara el último turno en común; si coincide y el atraso es de una ronda como mucho, la copia atrasada aplica con el motor los turnos que le faltan (también uno propio, con su generador). Si no coincide, si el atraso es mayor o si un turno falla, se usa el respaldo D-57 y D-67 (RF-09b, CL-31 a CL-33). | Decisión del humano. Mensajes `p2p.hello.lastTurns`, `p2p.catchUp` y `p2p.catchUpAck` (`contract/README.md`, sección 10.6; ADR 002, sección 3.6). |
| D-71 | `contract-lint` corre con `strictTypes` y `strictRequired` de `ajv` desactivados; el resto del modo estricto sigue activo. | Decisión del humano: esas dos comprobaciones fallan con propiedades que llegan por `$ref`, `allOf` o `if/then`, sin errores de contenido (`contract/README.md`, sección 13). |
| D-72 | Mientras ninguna capa implemente el contrato, los cambios de mensajes suben solo la versión del documento y `protocolVersion` sigue en `1` (contrato v1.1.0). La excepción termina con el primer PR que agregue DTOs en `backend/Protocol/` o con la primera build entregada a un jugador, lo que pase antes; desde ahí, todo cambio incompatible sube `protocolVersion`. | Decisión del Arquitecto, revisable por el humano (`contract/README.md`, sección 14). |
| D-73 | Partida libre: si la reproducción de turnos falla (un registro no se aplica o la huella final del receptor no coincide), gana siempre la copia que envió los registros, la que iba adelante, sin desempate por fecha ni por creador. Complementos de D-70: quien envía `p2p.catchUp` no envía `p2p.turn` hasta el acuse; el acuse deja entregados los turnos hasta `appliedThroughTurnNumber`; un turno ya entregado no se vuelve a comprobar contra las 48 horas. | Decisión del humano: "actualiza el desincronizado con la del otro" (`contract/README.md`, sección 10.6; ADR 002, secciones 3.5 y 3.6). |

### 10.2 Decisiones abiertas

| ID | Decisión | Opciones | Quién decide |
|---|---|---|---|
| DO-01 | ~~Fatiga~~ | Resuelta: D-18. | — |
| DO-02 | ~~Temporizador~~ | Resuelta: D-09. | — |
| DO-03 | ~~IA básica~~ | Resuelta: D-10, D-22, D-46 y RF-42. | — |
| DO-04 | ~~Momento del descarte forzado~~ | Resuelta: D-41 (DR-07, paso 4). La contradicción con la regla física queda anotada en `hero-realms-referencia.md`, sección 9.5, y no afecta al MVP. | — |
| DO-05 | ~~Multiplicador por mercado agotado~~ | Resuelta: D-17 y D-19. | — |
| DO-06 | ~~Primer jugador~~ | Resuelta: D-15. | — |
| DO-07 | ~~Resultado de la desconexión~~ | Resuelta: D-16 y D-23. | — |
| DO-08 | ~~Idioma de las cartas~~ | Resuelta: D-13 y D-50. | — |
| DO-09 | ~~Nombre del jugador~~ | Resuelta: D-14 y D-53. | — |
| DO-10 | ~~Partida libre con el anfitrión como servidor~~ | Resuelta: D-21. | — |
| DO-11 | ~~Fin de la partida libre~~ | Resuelta: D-20. | — |
| DO-12 | ~~Implementación de la sincronización de la partida libre~~ | Resuelta: D-51 (ADR 002). | — |
| DO-13 | ~~Deshacer después de "Jugar todas"~~ | Resuelta: D-56. | — |
| DO-14 | ~~Copias de una partida libre que no coinciden~~ | Resuelta: D-57 y D-67. | — |
| DO-15 | ~~Rendición en la partida libre con el rival desconectado~~ | Resuelta: D-58. | — |

Siguen abiertas en los ADR, sin efecto sobre el comportamiento del juego: DA-08 (cómo valida el invitado el certificado DTLS del anfitrión) y DA-12 (palabra clave `$schema` en los esquemas del contrato), las dos en el ADR 001.

## 11. Backlog (fuera del MVP)

En orden aproximado de prioridad:

1. Clases de personaje con su mazo, vida y poderes (D-08).
2. 2 contra 2 (modo Hydra: 75 de vida compartida, turno de equipo). Incluye retomar la forma original de CL-16.
3. 4 contra jefe (reglas de los mazos de jefe).
4. IA más inteligente que la básica, para jugar y para que el simulador mida mejor el equilibrio.
5. Nube para la partida libre: notificaciones de "tu rival jugó" y entrega de movimientos sin coincidir conectados. Con el ADR 002 basta un buzón de movimientos, que puede ir en Vercel: los juegos siguen ejecutando el motor y el buzón solo guarda y entrega registros de turno.
6. Cartas nuevas y cambios de equilibrio, medidos con el simulador. Las cartas que en el turno de un jugador necesiten la mano o el mazo del rival obligan a revisar el ADR 002.
7. API central de récords en Vercel y resultado firmado (DF-01, DF-03).
8. Unirse con un enlace o con Steam (DF-04).
9. Base de datos en la nube para el nombre y los récords del jugador (con la API de récords).
10. Arte definitivo.
