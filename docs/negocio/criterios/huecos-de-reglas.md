# Huecos de reglas: propuestas y criterios

Estado: v2 (T-005, corregido con las aclaraciones H-1 a H-7 del humano). **Las propuestas P-01 a P-18 son de Negocio y necesitan la confirmación del humano.** No son hechos del juego físico ni del digital: son respuestas razonables a huecos que el diseño (`docs/02-diseno-solucion.md`) no cierra. Si el humano las aprueba, el Arquitecto las pasa al diseño como DR (peticiones en `trazabilidad.md`, sección 6). La sección 0 no es propuesta: son decisiones del humano, salvo H-7.

Datos: `00-datos-de-ejemplo.md`.

## 0. Aclaraciones del humano sobre el turno (H-1 a H-7)

Corrigen el diseño actual. Hasta que el Arquitecto las pase al diseño (peticiones 7 a 12 de `trazabilidad.md`), los criterios las citan como H-N en "Cubre".

| ID | Aclaración | Estado |
|---|---|---|
| H-1 | Turnos estrictos: solo actúa el jugador activo; el rival no puede interrumpir. El descarte forzado se resuelve al comienzo del turno propio (RF-26, sin cambios). | Decisión del humano |
| H-2 | Se juegan todas las cartas de la mano: no se puede terminar el turno con cartas en la mano. Se juegan de a una en el orden que quiera el jugador, o con el botón "Jugar todas", que las juega en el orden de la mano. | Decisión del humano |
| H-3 | Los efectos de arriba de cada carta (oro, combate, vida, robar, etc.) se aplican solos al jugarla, en el orden escrito de arriba abajo. Si un efecto pide elegir (objetivo, "o", "puedes"), el jugador elige en ese momento. | Decisión del humano |
| H-4 | Acción accionable: el gasto de los campeones y el sacrificio. Opcional y manual; se usa en cualquier momento del turno propio o no se usa. "Preparar" un campeón vuelve a habilitar su gasto en el mismo turno. Antes de terminar el turno el juego avisa si quedan acciones accionables sin usar, y el jugador puede terminar igual. **Corrige RF-22:** el gasto sin elección ya no es automático. | Decisión del humano |
| H-5 | Marca oculta "orden importa" en los datos de la carta. Mientras haya en la mano alguna carta con la marca, "Jugar todas" está deshabilitado y esas cartas se resaltan. Sin ninguna en la mano, el botón vuelve a funcionar. Llevan la marca las cartas con sacrificio; el resto se propone en `../cartas-orden-importa.md`. | Decisión del humano; la lista ampliada es propuesta |
| H-6 | La mano siguiente se roba al terminar el turno propio y el jugador la ve durante el turno del rival; el rival solo ve cuántas cartas tiene. | Decisión del humano |
| H-7 | Los aliados se aplican solos en cuanto hay en juego otra carta de la misma facción; si piden elegir, se pregunta en ese momento. | **Supuesto de la sesión, pendiente de confirmar** |

## 1. Propuestas

| ID | Hueco | Propuesta | Alternativa descartada | Motivo |
|---|---|---|---|---|
| P-01 | Orden de los efectos de una carta | **Aceptada en parte por H-3** para los efectos de arriba de la carta. Sigue como propuesta para el resto: los efectos de un gasto, un aliado o un sacrificio también se resuelven en el orden del texto, cada uno completo antes del siguiente, y una elección se pide al llegar a su efecto. | Resolver primero todo lo automático y después las elecciones | Es el orden en que se lee la carta, es determinista y es la misma regla que H-3. |
| P-02 | Varios aliados que se habilitan a la vez (con H-7) | Primero se resuelven los efectos de arriba de la carta jugada (H-3). Después, los aliados habilitados se resuelven solos de a uno, por orden de entrada en juego de su carta (la más antigua primero). Si uno pide elegir, se pregunta antes de pasar al siguiente. Se repite hasta que no quede ninguno. Ya no incluye gastos, que son manuales (H-4). | Que el jugador elija el orden | Sin clics extra y determinista. El orden solo cambia el resultado cuando hay robos (barajado) o efectos que cuentan cartas en juego. |
| P-03 | Efecto con elección (de arriba, de aliado o de una acción accionable) | La elección se pide en el momento en que se llega al efecto (H-3, H-7); al activar un gasto con "o", se pide al activarlo. Mientras está pendiente, el jugador solo puede resolverla o rendirse. Si tiene una sola opción obligatoria, se confirma sola (D7). Si no hay ninguna opción válida, el efecto se salta sin preguntar (DR-15). Un efecto "puedes" se puede rechazar. **Reemplaza** la versión anterior ("la habilidad entera espera y es manual"), que contradecía H-7. | Dejar la elección pendiente y seguir jugando | Evita estados a medias y mantiene el orden de H-3. |
| P-04 | Comienzo del turno (resuelve DO-04) | En este orden: 1) sube el contador de turno y, si corresponde, el multiplicador pasa a x3; 2) fatiga; 3) comprobación de derrota; 4) si hay descartes pendientes, el jugador elige qué descartar viendo su mano completa (la que ya veía durante el turno del rival, H-6), antes de cualquier otra acción; 5) fase principal. El temporizador del turno corre desde el paso 4. | Descartar antes de la fatiga; o elegir el descarte sin ver la mano | La fatiga puede terminar la partida y entonces no tiene sentido pedir el descarte. Ver la mano es lo que hace el juego digital (D3) y lo que tiene sentido para elegir. |
| P-05 | Turno perdido por tiempo o desconexión | Cuenta como un turno: suma para el turno 40, recibe fatiga al empezar y cuenta para el paso de x2 a x3. | No contarlo | El contador es de la partida (DR-04) y no depende de lo que haga el jugador. |
| P-06 | Descartes y elecciones pendientes cuando se agota el tiempo | Se anulan: en la fase de descarte toda la mano va al descarte igual, así que los descartes no pasan al turno siguiente. Una elección pendiente se descarta sin efecto, pero lo ya pagado para activarla no se devuelve: un campeón cuyo gasto se activó queda gastado hasta que la fase de descarte lo prepara (DR-20). | Descartar al azar o arrastrarlos | Con la mano entera en el descarte el resultado es el mismo y no hace falta azar. |
| P-07 | Modificador de compra (DR-16 y Bribe) | Caduca al final del turno. Se consume en la primera compra a la que se aplica. Si el último activado no se aplica a la carta comprada (Bribe y un campeón), la carta va al descarte y el modificador sigue activo para la próxima acción; el anterior no revive. La gema de fuego es una "carta" para Deception y Rasmus y no es una acción para Bribe. | Que el modificador anterior vuelva a valer | DR-16 dice "vale solo el último activado"; revivir el anterior sería combinarlos, que es lo que D5 evita. |
| P-08 | Rebarajado en cualquier robo | Vale para cualquier robo o revelación del turno, no solo la fase de robo. Solo se baraja cuando hay que robar y el mazo está vacío. Las cartas en juego no entran en el mazo nuevo. | Barajar en cuanto el mazo queda vacío | Coincide con la regla física (referencia 4.3) y no adelanta un punto sin retorno. |
| P-09 | Aturdir campeones propios | No se puede: "aturde a un campeón objetivo" solo ofrece campeones rivales, igual que los ataques (DR-35). | Permitirlo | Aturdir es un efecto dañino; DR-35 ya lo prohíbe y en 1 contra 1 no tiene uso. |
| P-10 | Comprar de la fila con el mazo de mercado vacío | Se puede deshacer, porque no revela nada (primera frase de DR-50, igual que DR-51). | Punto sin retorno siempre | Coherente con la definición de punto sin retorno. Es poco frecuente; si el humano prefiere la regla simple, se invierte CA-812. |
| P-11 | IA sin combate suficiente para aturdir a un guardia | Si quedan guardias preparados que no puede aturdir, la IA no ataca y pierde el combate. | Dañar al guardia de menos defensa | Es lo que permite DR-32 sin agregar inteligencia; dañar sin aturdir no sirve de nada. |
| P-12 | IA: "no usa sacrificios" frente a "acepta los opcionales" | "No usa sacrificios" se refiere a las habilidades de sacrificio de sus cartas. Los efectos opcionales "puedes sacrificar una carta" (Death Touch, The Rot y otros) los acepta con la primera carta válida. | Rechazar todo sacrificio | RF-42 se contradice en ese caso; la propuesta respeta las dos frases en lo que dicen literalmente. |
| P-13 | Tiempo del turno al terminar la pausa | El turno del jugador conectado empieza con su límite completo cuando termina la pausa. | Descontar el tiempo de la pausa | Durante la pausa nadie puede jugar. |
| P-14 | Movimiento pendiente al vencer las 48 horas | No cuenta ningún turno que no se haya entregado al otro juego antes del límite. Los dos juegos calculan el resultado con el último estado que tienen los dos. | Contar el turno jugado antes del límite aunque se entregue después | Así los dos juegos llegan al mismo resultado sin depender de relojes ni de quién abre primero. Coste: un jugador puede perder un turno jugado si el rival no se conecta. |
| P-15 | Orden de las jugadas de la IA (RF-42 con H-4) | La IA juega las cartas en el orden de su mano, sin tener en cuenta la marca "orden importa". Después de cada carta jugada, usa el gasto de cada campeón propio preparado, por orden de entrada en juego. Las cartas robadas se agregan al final de la mano. Después compra y ataca (CA-607, CA-609). | Jugar toda la mano y usar los gastos al final | Así un "prepara un campeón" jugado después de un gasto no se desperdicia y la IA sigue siendo determinista. |
| P-16 | "Jugar todas" con robos y elecciones | Juega las cartas de la mano en su orden. Si un efecto pide elegir entre más de una opción, el botón espera a que el jugador elija y después sigue. Una carta robada mientras tanto se agrega al final de la mano y también se juega; si tiene la marca "orden importa", el botón se detiene ahí y la resalta. | Jugar solo las cartas que había al pulsar | Cumple "se juegan todas" (H-2) sin saltarse la marca (H-5). |
| P-17 | Tiempo agotado con cartas en la mano (H-2 y RF-08) | Agotar el tiempo no es terminar el turno: se aplican la fase de descarte y la de robo y las cartas que quedan en la mano van al descarte, como dice RF-08. | Jugar solas las cartas de la mano antes del descarte | RF-08 dice "sin resolver lo pendiente" y no hace falta azar ni elecciones. |
| P-18 | Rendirse con turnos estrictos (H-1 y RF-06) | Rendirse no es una jugada del juego: se puede en cualquier momento, también en el turno del rival (RF-06, CA-022). | Solo en el turno propio | RF-06 dice "en cualquier momento" y no cambia el estado del turno del rival. |

## 2. Descarte forzado (DO-04)

- **Regla del MVP:** D3 y RF-26. El jugador obligado a descartar elige qué carta descartar al comienzo de su propio turno.
- **Momento exacto propuesto:** P-04, paso 4. Después de la fatiga y de la comprobación de derrota, antes de jugar nada, viendo su mano completa de 5 cartas. No puede jugar, comprar ni usar habilidades hasta resolver los descartes pendientes.
- **Regla física:** según la comparación oficial del juego digital (D3), en el juego físico el afectado descarta durante el turno del rival, en cuanto se resuelve el efecto. La hoja de reglas no se pudo comprobar en esta tarea (sin acceso a la red). Lo que se sabe está corregido en `hero-realms-referencia.md`, sección 9.5, marcado como no verificado. No afecta al MVP.

## 3. Criterios

### CA-801 Orden de los efectos de una carta

- Cubre: H-3 (P-01 aceptada en esta parte), RF-23, DR-34
- Dado S2-FB
- Cuando Ana juega Fire Bomb
- Entonces primero gana 8 C, después elige el campeón a aturdir (Orc Grunt o Man-at-Arms) y, cuando lo elige, roba el Gold de arriba de su mazo. No roba antes de elegir.

### CA-802 Varios aliados a la vez, por orden de entrada en juego

- Cubre: P-02, H-7, RF-22, DR-12
- Dado S4 con un Orc Grunt de Ana en juego que entró antes este turno y ya usó su gasto
- Cuando Ana juega Spark
- Entonces se resuelve Spark (3 C y 1 descarte pendiente para Bruno) y después, solas y en este orden: el aliado de Orc Grunt (roba la carta de arriba de su mazo), porque Orc Grunt entró antes, y el aliado de Spark (2 C).

### CA-803 Al entrar un campeón se aplican los aliados, no su gasto

- Cubre: P-02, H-4, H-7, RF-22
- Dado S4 con Orc Grunt en la mano de Ana en lugar de un Gold, y Ana ya jugó Spark (3 C, sin aliado todavía)
- Cuando Ana juega Orc Grunt
- Entonces Orc Grunt entra preparado y se resuelven solos, en este orden: el aliado de Spark (2 C), que entró antes, y el aliado de Orc Grunt (roba 1). El gasto de Orc Grunt no se aplica solo: reserva 5 C y el gasto queda disponible. Si Ana lo usa, la reserva pasa a 7 C y Orc Grunt queda gastado.

### CA-804 El aliado con elección pregunta en el momento

- Cubre: P-03, H-3, H-7, RF-22, RF-23, DR-34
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
- Dado S4 (partida con tiempo, 1 minuto) con la numeración desplazada: Ana juega el turno 39, ataca a Bruno con 14 (20 → 6) y le deja 2 descartes pendientes; mercado no agotado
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
- Entonces la gema va a su mano y puede jugarla en este turno. Si en cambio el modificador activo es el de Bribe, la gema va al descarte y el modificador de Bribe sigue activo.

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

### CA-812 Compra con el mazo de mercado vacío

- Cubre: P-10, DR-50, RF-28
- Dado CA-310 (el mercado está agotado y Ana compró Influence; la posición 2 quedó vacía)
- Cuando Ana pulsa deshacer
- Entonces Influence vuelve a la posición 2 y Ana vuelve a tener 2 G.

### CA-813 Derrota por fatiga antes de descartar

- Cubre: P-04, DR-03
- Dado CA-807, pero Bruno llega al turno 40 con 1 de vida
- Cuando la fatiga le hace 1 de daño
- Entonces Bruno pierde al instante y no se le piden los descartes pendientes.

### CA-814 "Jugar todas" con una carta robada

- Cubre: P-16, H-2, H-5, H-7
- Dado S4 con Orc Grunt en la mano de Ana en lugar del último Gold (mano Spark, Elven Curse, Gold, Gold, Orc Grunt) y un Gold arriba de su mazo. Supone que Orc Grunt no lleva la marca "orden importa" (`../cartas-orden-importa.md`, sección 3)
- Cuando Ana pulsa "Jugar todas"
- Entonces se juegan Spark, Elven Curse (con los aliados de las dos: 14 C), Gold, Gold y Orc Grunt; al entrar Orc Grunt su aliado roba el Gold, que se agrega al final de la mano y el botón también lo juega. Reserva: 3 G y 14 C, mano vacía y el gasto de Orc Grunt sin usar. Si la carta robada tuviera la marca, el botón se detendría y la dejaría resaltada en la mano.
