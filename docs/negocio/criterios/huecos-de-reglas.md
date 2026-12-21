# Huecos de reglas: decisiones y criterios

Estado: v4 (T-005, cierre). **El humano aprobó todas las propuestas P-NN de Negocio y las interpretaciones I-N de la sesión, salvo P-10, que se invierte, y P-19, que queda retirada** (sección 1). Cambió además H-12 (sección 0). No son hechos del juego físico ni del digital: son respuestas a huecos que el diseño (`docs/02-diseno-solucion.md`) no cierra. El Arquitecto las pasa al diseño (peticiones en `trazabilidad.md`, sección 6). Las filas H-N de la sección 0 son decisiones del humano.

Datos: `00-datos-de-ejemplo.md`.

## 0. Decisiones del humano sobre el turno (H-1 a H-13)

Corrigen el diseño actual. Hasta que el Arquitecto las pase al diseño (peticiones 7 a 15 de `trazabilidad.md`), los criterios las citan como H-N en "Cubre". Cuando una decisión posterior contradice a una anterior, manda la posterior.

| ID | Decisión | Estado |
|---|---|---|
| H-1 | Turnos estrictos: solo actúa el jugador activo; el rival no puede interrumpir. El descarte forzado se resuelve al comienzo del turno propio (RF-26, sin cambios). | Decisión del humano |
| H-2 | Se juegan todas las cartas de la mano: no se puede terminar el turno con cartas en la mano. Se juegan de a una en el orden que quiera el jugador, o con el botón "Jugar todas", que las juega en el orden de la mano. | Decisión del humano |
| H-3 | Los efectos de arriba de cada carta (oro, combate, vida, robar, etc.) se aplican solos al jugarla, en el orden escrito de arriba abajo. Si un efecto pide elegir (objetivo, "o", "puedes"), el jugador elige en ese momento. | Decisión del humano |
| H-4 | Acciones accionables, opcionales y manuales; "preparar" vuelve a habilitar el gasto en el mismo turno. **Corregida por H-8** en qué son y en qué avisa el fin de turno. **Corrige RF-22:** el gasto sin elección ya no es automático. | Decisión del humano, corregida por H-8 |
| H-5 | Marca oculta "orden importa" y botón "Jugar todas". **Reemplazada por H-13** en qué cartas la llevan y en cómo se comporta el botón. | Reemplazada |
| H-6 | La mano siguiente se roba al terminar el turno propio y el jugador la ve durante el turno del rival; el rival solo ve cuántas cartas tiene. | Decisión del humano |
| H-7 | Los aliados se aplican solos en cuanto hay en juego otra carta de la misma facción; si piden elegir, se pregunta en ese momento. | **Confirmado por el humano** |
| H-8 | Dos clases de acción accionable: (a) **acción normal**, el gasto de un campeón; (b) **autosacrificio**, sacrificar la propia carta (Fire Gem, Influence, Word of Power, Fire Bomb, Nature's Bounty, Wolf Form). El autosacrificio no tiene un orden importante y se puede usar al final del turno. El aviso al terminar el turno solo recuerda los gastos sin usar y nunca menciona los autosacrificios: el juego no incita a sacrificar cartas. | Decisión del humano |
| H-9 | El combate acumulado y el oro disponible se calculan solos y se muestran en contadores. | Decisión del humano |
| H-10 | Las cartas en juego con un gasto disponible (sin usar) quedan resaltadas, para sugerir usarlo. | Decisión del humano |
| H-11 | No se puede atacar (ni al rival ni a sus campeones) mientras queden cartas en la mano. | Decisión del humano |
| H-12 | **Cambiada en el cierre de T-005.** Sacrificar una carta, la propia (autosacrificio) o cualquier otra de la mano o del descarte (Death Touch, The Rot, Dark Reward, Life Drain, Lys, Krythos, Tyrannor), **se puede deshacer** mientras no termine el turno. Solo son irreversibles las acciones que modifican el mazo (robar, revelar, barajar) o la tienda (comprar de la fila, también con el mazo de mercado vacío: P-10 invertida). Comprar una gema de fuego se sigue pudiendo deshacer (DR-51, decisión anterior del humano). La versión anterior, que hacía irreversible el sacrificio de otra carta, queda sin efecto. | Decisión del humano |
| H-13 | La marca oculta "orden importa" la llevan solo las 7 cartas que sacrifican otra carta (las de H-12), porque el jugador puede querer sacrificar una carta que todavía está en su mano. "Jugar todas" se cancela por una carta con la marca y la resalta. | Decisión del humano; el detalle es I-4 |

### 0.1 Interpretaciones de la sesión (aprobadas por el humano)

| ID | Interpretación | Criterios |
|---|---|---|
| I-1 | Con H-11, los efectos que cuentan cartas propias en juego (Close Ranks, Recruit, Kraka, Master Weyan, Man-at-Arms, Wolf Shaman, Tithe Priest) se recalculan cada vez que entra una carta que cuentan, también si ya se aplicaron o si el gasto ya se usó. Como en el turno propio esas cuentas solo suben y no se ataca con cartas en la mano, el orden de juego no cambia el resultado. Vale igual para la vida: como la vida solo sube en el turno propio, aplicar el tope (DR-02) al final o en cada paso da lo mismo. | CA-148, CA-816 |
| I-2 | Las cartas que la versión anterior proponía marcar (Rally the Troops, Domination, Bribe, Deception, Rasmus, Elven Gift, Rampage, Grak, Smash and Grab, Command, Death Threat, Recruit, Close Ranks, Kraka) y las de autosacrificio quedan sin marca. Fire Gem no lleva marca. | `../cartas-orden-importa.md`, sección 2 |
| I-3 | El autosacrificio se puede deshacer (CL-22 se mantiene). Con H-12 cambiada, el sacrificio de otra carta también. | CA-503, CA-149, CA-518 |
| I-4 | Si al pulsar "Jugar todas" hay en la mano una carta con la marca, el botón **no juega nada** y la resalta (no juega primero las cartas anteriores a ella). Si mientras juega entra en la mano una carta con la marca (por un robo), se detiene en ese momento, sin jugar las cartas que quedan, y la resalta. Motivo: la carta marcada puede querer sacrificar cualquiera de las que siguen en la mano, así que jugarlas antes le quitaría opciones. El botón siempre se ve habilitado; cuando cancela, lo dice. | CA-139, CA-150 |
| I-5 | H-8 cambia solo la parte de habilidades del aviso de fin de turno. El aviso sigue recordando el combate sin gastar y las cartas que se pueden comprar (RF-24, D9). | CA-125, CA-142 |

## 1. Propuestas

Estado de cada una tras el cierre de T-005: **aprobada** por el humano, salvo P-02 (retirada antes), P-10 (invertida) y P-19 (retirada).

| ID | Estado | Hueco | Regla | Alternativa descartada | Motivo |
|---|---|---|---|---|---|
| P-01 | Aprobada | Orden de los efectos de una carta | Los efectos de arriba de la carta siguen H-3. Los efectos de un gasto, un aliado o un autosacrificio también se resuelven en el orden del texto, cada uno completo antes del siguiente, y una elección se pide al llegar a su efecto. | Resolver primero todo lo automático y después las elecciones | Es el orden en que se lee la carta, es determinista y es la misma regla que H-3. |
| P-02 | Retirada | ~~Varios aliados que se habilitan a la vez~~ | Con H-7 confirmado e I-1, el orden entre aliados que se habilitan a la vez no cambia el resultado: todos son del mismo jugador y las cuentas se recalculan. Si alguno pide elegir, se pregunta antes de pasar al siguiente (H-7). El orden en que aparecen en el registro lo fija el contrato, siempre el mismo (RNF-04). | — | Ya no es una regla de comportamiento. |
| P-03 | Aprobada | Elección pendiente | El momento de la elección lo fijan H-3 y H-7, y la única opción, el efecto sin objetivo y el "puedes" ya están en RF-23, D7 y DR-15. Mientras una elección está pendiente, el jugador solo puede resolverla o rendirse (P-18); no puede jugar otra carta, comprar, atacar ni deshacer. | Dejar la elección pendiente y seguir jugando | Evita estados a medias. |
| P-04 | Aprobada | Comienzo del turno (resuelve DO-04) | En este orden: 1) sube el contador de turno y, si corresponde, el multiplicador pasa a x3; 2) fatiga; 3) comprobación de derrota; 4) si hay descartes pendientes, el jugador elige qué descartar viendo su mano completa (la que ya veía durante el turno del rival, H-6), antes de cualquier otra acción; 5) fase principal. El temporizador del turno corre desde el paso 4. | Descartar antes de la fatiga; o elegir el descarte sin ver la mano | La fatiga puede terminar la partida y entonces no tiene sentido pedir el descarte. Ver la mano es lo que hace el juego digital (D3) y lo que tiene sentido para elegir. |
| P-05 | Aprobada | Turno perdido por tiempo o desconexión | Cuenta como un turno: suma para el turno 40, recibe fatiga al empezar y cuenta para el paso de x2 a x3. | No contarlo | El contador es de la partida (DR-04) y no depende de lo que haga el jugador. |
| P-06 | Aprobada | Descartes y elecciones pendientes cuando se agota el tiempo | Se anulan: en la fase de descarte toda la mano va al descarte igual, así que los descartes no pasan al turno siguiente. Una elección pendiente se descarta sin efecto, pero lo ya pagado para activarla no se devuelve: un campeón cuyo gasto se activó queda gastado hasta que la fase de descarte lo prepara (DR-20). | Descartar al azar o arrastrarlos | Con la mano entera en el descarte el resultado es el mismo y no hace falta azar. |
| P-07 | Aprobada | Modificador de compra (DR-16 y Bribe) | Caduca al final del turno. Se consume en la primera compra a la que se aplica. Si el último activado no se aplica a la carta comprada (Bribe y un campeón), la carta va al descarte y el modificador sigue activo para la próxima acción; el anterior no revive. La gema de fuego es una "carta" para Deception y Rasmus y no es una acción para Bribe. | Que el modificador anterior vuelva a valer | DR-16 dice "vale solo el último activado"; revivir el anterior sería combinarlos, que es lo que D5 evita. |
| P-08 | Aprobada | Rebarajado en cualquier robo | Vale para cualquier robo o revelación del turno, no solo la fase de robo. Solo se baraja cuando hay que robar y el mazo está vacío. Las cartas en juego no entran en el mazo nuevo. | Barajar en cuanto el mazo queda vacío | Coincide con la regla física (referencia 4.3) y no adelanta un punto sin retorno. |
| P-09 | Aprobada | Aturdir campeones propios | No se puede: "aturde a un campeón objetivo" solo ofrece campeones rivales, igual que los ataques (DR-35). | Permitirlo | Aturdir es un efecto dañino; DR-35 ya lo prohíbe y en 1 contra 1 no tiene uso. |
| P-10 | **Invertida por el humano** | Comprar de la fila con el mazo de mercado vacío | Es un punto sin retorno, como cualquier compra de la fila: modifica la tienda (H-12). | Deshacerla porque no revela nada (propuesta original de Negocio) | Decisión del humano: la regla simple, sin excepciones. CA-812 queda invertido. |
| P-11 | Aprobada | IA sin combate suficiente para aturdir a un guardia | Si quedan guardias preparados que no puede aturdir, la IA no ataca y pierde el combate. | Dañar al guardia de menos defensa | Es lo que permite DR-32 sin agregar inteligencia; dañar sin aturdir no sirve de nada. |
| P-12 | Aprobada | IA: "no usa sacrificios" frente a "acepta los opcionales" | La IA rechaza siempre los efectos "puedes sacrificar" (Death Touch, The Rot, Dark Reward, Life Drain y los gastos de Lys, Krythos y Tyrannor), y tampoco usa los autosacrificios. Acepta los demás efectos opcionales ("puedes robar", Smash and Grab). | Aceptar el sacrificio con la primera carta válida | Con "la primera carta válida" la IA podría sacrificar su mejor carta. Rechazar es determinista, no agrega inteligencia y respeta "no usa sacrificios" de RF-42 al pie de la letra. |
| P-13 | Aprobada | Tiempo del turno al terminar la pausa | El turno del jugador conectado empieza con su límite completo cuando termina la pausa. | Descontar el tiempo de la pausa | Durante la pausa nadie puede jugar. |
| P-14 | Aprobada | Movimiento pendiente al vencer las 48 horas | No cuenta ningún turno que no se haya entregado al otro juego antes del límite. Los dos juegos calculan el resultado con el último estado que tienen los dos. | Contar el turno jugado antes del límite aunque se entregue después | Así los dos juegos llegan al mismo resultado sin depender de relojes ni de quién abre primero. Coste: un jugador puede perder un turno jugado si el rival no se conecta. |
| P-15 | Aprobada | Orden de las jugadas de la IA (RF-42 con H-8 y H-11) | La IA juega las cartas en el orden de su mano, sin tener en cuenta la marca. Después de cada carta jugada, usa el gasto de cada campeón propio preparado, por orden de entrada en juego. Las cartas robadas se agregan al final de la mano y también se juegan. No usa autosacrificios. Con la mano vacía, compra (CA-607); si una compra va a su mano (Deception), la juega antes de seguir; ataca solo con la mano vacía (H-11, CA-609). | Jugar toda la mano y usar los gastos al final | Así un "prepara un campeón" jugado después de un gasto no se desperdicia y la IA sigue siendo determinista. |
| P-16 | Aprobada | "Jugar todas" con robos y elecciones | Juega las cartas de la mano en su orden. Si un efecto pide elegir entre más de una opción, el botón espera a que el jugador elija y después sigue. Una carta robada mientras tanto se agrega al final de la mano y también se juega. Lo que pasa con una carta con la marca es I-4. | Jugar solo las cartas que había al pulsar | Cumple "se juegan todas" (H-2). |
| P-17 | Aprobada | Tiempo agotado con cartas en la mano (H-2 y RF-08) | Agotar el tiempo no es terminar el turno: se aplican la fase de descarte y la de robo y las cartas que quedan en la mano van al descarte, como dice RF-08. | Jugar solas las cartas de la mano antes del descarte | RF-08 dice "sin resolver lo pendiente" y no hace falta azar ni elecciones. |
| P-18 | Aprobada | Rendirse con turnos estrictos (H-1 y RF-06) | Rendirse no es una jugada del juego: se puede en cualquier momento, también en el turno del rival (RF-06, CA-022). | Solo en el turno propio | RF-06 dice "en cualquier momento" y no cambia el estado del turno del rival. |
| P-19 | **Retirada** | ~~Rechazar un "puedes sacrificar"~~ | Con H-12 cambiada ningún sacrificio es punto sin retorno, así que no hace falta distinguir si se rechaza o se acepta. | — | Ya no es un hueco. |
| P-20 | Aprobada | Recálculo (I-1) cuando una compra vuelve a la mano | Si con la mano ya vacía una compra va a la mano (Deception) y el jugador la juega, los efectos que cuentan cartas en juego se recalculan otra vez. Mientras esa carta esté en la mano no se puede atacar (H-11). | Fijar los valores la primera vez que la mano queda vacía | Es la misma regla de I-1, sin excepciones; el recálculo solo suma, así que no invalida nada ya gastado. |

## 2. Descarte forzado (DO-04)

- **Regla del MVP:** D3 y RF-26. El jugador obligado a descartar elige qué carta descartar al comienzo de su propio turno.
- **Momento exacto (P-04, aprobada):** paso 4. Después de la fatiga y de la comprobación de derrota, antes de jugar nada, viendo su mano completa de 5 cartas. No puede jugar, comprar ni usar habilidades hasta resolver los descartes pendientes.
- **Regla física:** según la comparación oficial del juego digital (D3), en el juego físico el afectado descarta durante el turno del rival, en cuanto se resuelve el efecto. La hoja de reglas no se pudo comprobar en esta tarea (sin acceso a la red). Lo que se sabe está corregido en `hero-realms-referencia.md`, sección 9.5, marcado como no verificado. No afecta al MVP.

## 3. Criterios

### CA-801 Orden de los efectos de una carta

- Cubre: H-3, P-01, RF-23, DR-34
- Dado S2-FB
- Cuando Ana juega Fire Bomb
- Entonces primero gana 8 C, después elige el campeón a aturdir (Orc Grunt o Man-at-Arms) y, cuando lo elige, roba el Gold de arriba de su mazo. No roba antes de elegir.

### CA-802 Varios aliados a la vez se aplican solos

- Cubre: H-7, RF-22, DR-12
- Dado S4 con un Orc Grunt de Ana en juego que entró antes este turno y ya usó su gasto
- Cuando Ana juega Spark
- Entonces se resuelve Spark (3 C y 1 descarte pendiente para Bruno) y después se aplican solos, sin que Ana pulse nada, el aliado de Orc Grunt (roba la carta de arriba de su mazo) y el aliado de Spark (2 C). El orden entre los dos lo fija el contrato y es siempre el mismo; el resultado no depende de él (P-02 retirada).

### CA-803 Al entrar un campeón se aplican los aliados, no su gasto

- Cubre: H-7, H-8, RF-22
- Dado S4 con Orc Grunt en la mano de Ana en lugar de un Gold, y Ana ya jugó Spark (3 C, sin aliado todavía)
- Cuando Ana juega Orc Grunt
- Entonces Orc Grunt entra preparado y se aplican solos el aliado de Spark (2 C) y el aliado de Orc Grunt (roba 1). El gasto de Orc Grunt no se aplica solo: reserva 5 C y el gasto queda disponible, con Orc Grunt resaltado (H-10). Si Ana lo usa, la reserva pasa a 7 C y Orc Grunt queda gastado.

### CA-804 El aliado con elección pregunta en el momento

- Cubre: H-3, H-7, RF-22, RF-23, DR-34
- Dado S2-UG, con Street Thug de Ana en juego y Death Threat en su mano
- Cuando Ana juega Death Threat
- Entonces primero se aplican los efectos de arriba, en orden: +1 C y roba el Gold de arriba de su mazo. Después se habilita el aliado (Street Thug es del Guild) y se pide el objetivo en ese momento, sin dejarlo como habilidad disponible para más tarde. Orc Grunt es el único objetivo válido (Wolf Shaman está protegido por el guardia): se elige solo (D7) y queda aturdido. Si Bruno no tuviera campeones, el aliado se saltaría sin preguntar (DR-15, CA-123).

### CA-805 El turno perdido cuenta

- Cubre: P-05, DR-04, DR-05, RF-08
- Dado S6, después de CA-309 (el mercado se agotó en el turno 39)
- Cuando el turno 40 de Bruno se pierde por tiempo
- Entonces al comenzar el turno 40 el multiplicador pasa a x3 y Bruno recibe 3 de fatiga (30 → 27) aunque después pierda el turno; el siguiente es el turno 41 de Ana, con fatiga de 3.

### CA-806 Descartes pendientes con tiempo agotado

- Cubre: P-06, RF-08, RF-26, CL-17
- Dado S4, y empieza el turno 16 de Bruno con 2 descartes pendientes
- Cuando se agotan sus 60 segundos sin que elija
- Entonces los descartes pendientes se anulan; en la fase de descarte las 5 cartas de su mano van al descarte (que pasa de 7 a 12). En la fase de robo roba las 4 cartas de su mazo, baraja el descarte de 12 como mazo nuevo y roba 1 más: queda con 5 en la mano, mazo de 11 y descarte de 0. El turno 17 de Ana empieza sin descartes pendientes para nadie.

### CA-807 Orden al comenzar el turno

- Cubre: P-04, RF-26, DR-04, DR-03
- Dado S4 (partida con tiempo, 1 minuto) con la numeración desplazada: Ana juega el turno 39, juega toda su mano (3 G y 14 C), ataca a Bruno con 14 (20 → 6) y le deja 2 descartes pendientes; mercado no agotado
- Cuando empieza el turno 40 de Bruno
- Entonces, en este orden: la fatiga le hace 1 de daño (6 → 5); como sigue con vida, debe elegir 2 cartas de su mano de 5 (Gold, Gold, Ruby, Influence, Orc Grunt), que ve completa; hasta elegirlas no puede hacer nada más; su temporizador corre desde ese momento. Después empieza la fase principal.

### CA-808 No se aturden campeones propios

- Cubre: P-09, DR-35, DR-34
- Dado S2-FB (Ana tiene Tithe Priest en juego)
- Cuando Ana elige el objetivo de "aturde a un campeón objetivo" de Fire Bomb
- Entonces Tithe Priest no aparece entre las opciones, y si Ana envía esa jugada el servidor la rechaza.

### CA-809 Modificador de compra y gemas de fuego

- Cubre: P-07, DR-16, DR-24
- Dado S3
- Cuando Ana juega Deception (modificador: próxima carta a la mano) y compra una gema de fuego
- Entonces la gema va a su mano y debe jugarla en este turno (H-2). Si en cambio el modificador activo es el de Bribe, la gema va al descarte y el modificador de Bribe sigue activo.

### CA-810 Se baraja solo cuando hace falta

- Cubre: P-08, DR-21
- Dado S7, con el mazo de Ana de 3 cartas (Ruby, Gold, Dagger)
- Cuando, en la fase de robo, Ana roba 5
- Entonces roba las 3 del mazo, baraja el descarte como mazo nuevo y roba 2 más. Si su mazo hubiera tenido exactamente 5 cartas, habría robado las 5 sin barajar y el descarte esperaría al próximo robo.

### CA-811 Las cartas en juego no entran al barajar

- Cubre: P-08, DR-21, DR-50
- Dado S7-M (mazo vacío, descarte de 8), y Ana jugó Gold y Gold antes
- Cuando juega Command
- Entonces el mazo nuevo tiene las 8 cartas del descarte; los dos Gold y Command siguen en juego.

### CA-812 Comprar de la fila con el mazo de mercado vacío no se deshace

- Cubre: P-10 (invertida), H-12, DR-50, RF-28, CL-24
- Dado CA-310 (el mercado está agotado y Ana compró Influence con 2 G; la posición 2 quedó vacía y la reserva en 0 G)
- Cuando Ana quiere deshacer
- Entonces deshacer no está disponible: Influence sigue en su descarte, la posición 2 sigue vacía y la reserva sigue en 0 G. Aunque no salió ninguna carta nueva, la compra modificó la tienda.

### CA-813 Derrota por fatiga antes de descartar

- Cubre: P-04, DR-03
- Dado CA-807, pero Bruno llega al turno 40 con 1 de vida
- Cuando la fatiga le hace 1 de daño
- Entonces Bruno pierde al instante y no se le piden los descartes pendientes.

### CA-814 "Jugar todas" con una carta robada sin marca

- Cubre: P-16, H-2, H-7, H-13
- Dado S4 con Orc Grunt en la mano de Ana en lugar del último Gold (mano Spark, Elven Curse, Gold, Gold, Orc Grunt) y un Gold arriba de su mazo. Ninguna de estas cartas lleva la marca (`../cartas-orden-importa.md`)
- Cuando Ana pulsa "Jugar todas"
- Entonces se juegan Spark, Elven Curse (con los aliados de las dos: 14 C), Gold, Gold y Orc Grunt; al entrar Orc Grunt su aliado roba el Gold, que se agrega al final de la mano y el botón también lo juega. Reserva: 3 G y 14 C, mano vacía y el gasto de Orc Grunt sin usar. Si la carta robada tuviera la marca, el botón se detendría (CA-150).

### CA-815 Rechazar el sacrificio y deshacer

- Cubre: H-12, RF-28 (P-19 retirada)
- Dado S1-TO (mano Death Touch, Ruby, Profit, Tithe Priest, Fire Gem), y Ana jugó Ruby (2 G)
- Cuando juega Death Touch, rechaza sacrificar (2 C) y pulsa deshacer
- Entonces Death Touch vuelve a su mano y la reserva vuelve a 2 G y 0 C. Si en cambio hubiera sacrificado una carta, deshacer también estaría disponible (CA-518).

### CA-816 Recálculo con una compra que vuelve a la mano

- Cubre: P-20, I-1, H-11, DR-16
- Dado S3-W (S3 con Wolf Shaman de Ana en juego, preparado, además de Street Thug). Ana jugó toda su mano: Bribe y después Deception (el último modificador es el de Deception: la próxima carta comprada va a la mano), con el Gold robado: 10 G. Usó el gasto de Wolf Shaman: +2 C (no hay otra carta Wild suya en juego)
- Cuando compra Spark (1) y, como va a su mano, la juega
- Entonces Spark da 3 C y su aliado 2 C (Wolf Shaman es Wild), y el gasto de Wolf Shaman se recalcula: +1 C por Spark. Reserva: 9 G y 8 C (2 + 3 + 2 + 1). Bruno queda con 1 descarte pendiente. Mientras Spark estuvo en la mano, Ana no podía atacar (H-11). Con la alternativa descartada, la reserva sería 7 C.
