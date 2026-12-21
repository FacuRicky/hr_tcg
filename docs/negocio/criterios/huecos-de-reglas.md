# Huecos de reglas: propuestas y criterios

Estado: v1 (T-005). **Todo lo de este archivo es propuesta de Negocio y necesita la confirmación del humano.** No son hechos del juego físico ni del digital: son respuestas razonables a huecos que el diseño (`docs/02-diseno-solucion.md`) no cierra. Si el humano las aprueba, el Arquitecto las pasa al diseño como DR (peticiones en `trazabilidad.md`, sección 6).

Datos: `00-datos-de-ejemplo.md`.

## 1. Propuestas

| ID | Hueco | Propuesta | Alternativa descartada | Motivo |
|---|---|---|---|---|
| P-01 | Orden de los efectos de una carta | Los efectos de una habilidad se resuelven en el orden del texto, cada uno completo antes del siguiente. Una elección se pide al llegar a su efecto. | Resolver primero todo lo automático y después las elecciones | Es el orden en que se lee la carta y es determinista. |
| P-02 | Varias habilidades automáticas a la vez | Después de cada acción, las habilidades automáticas habilitadas se resuelven de a una, por orden de entrada en juego de su carta (la más antigua primero). En una misma carta, el gasto antes que el aliado. Se repite hasta que no quede ninguna. | Que el jugador elija el orden | Sin clics extra (D4) y determinista. El orden solo cambia el resultado cuando hay robos (barajado). |
| P-03 | Habilidad con una parte que pide elección | La habilidad entera es manual: no se aplica sola ninguna parte. Al activarla se resuelve en orden (P-01). Si la elección tiene una sola opción obligatoria, se confirma sola (D7). Una habilidad "aturde a un campeón objetivo" sin objetivos válidos no se ofrece. | Aplicar sola la parte sin elección y pedir el resto | Evita que una habilidad quede a medias y es más fácil de mostrar. |
| P-04 | Comienzo del turno (resuelve DO-04) | En este orden: 1) sube el contador de turno y, si corresponde, el multiplicador pasa a x3; 2) fatiga; 3) comprobación de derrota; 4) si hay descartes pendientes, el jugador elige qué descartar viendo su mano completa, antes de cualquier otra acción; 5) fase principal y habilidades automáticas. El temporizador del turno corre desde el paso 4. | Descartar antes de la fatiga; o elegir el descarte sin ver la mano | La fatiga puede terminar la partida y entonces no tiene sentido pedir el descarte. Ver la mano es lo que hace el juego digital (D3) y lo que tiene sentido para elegir. |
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

## 2. Descarte forzado (DO-04)

- **Regla del MVP:** D3 y RF-26. El jugador obligado a descartar elige qué carta descartar al comienzo de su propio turno.
- **Momento exacto propuesto:** P-04, paso 4. Después de la fatiga y de la comprobación de derrota, antes de jugar nada, viendo su mano completa de 5 cartas. No puede jugar, comprar ni usar habilidades hasta resolver los descartes pendientes.
- **Regla física:** según la comparación oficial del juego digital (D3), en el juego físico el afectado descarta durante el turno del rival, en cuanto se resuelve el efecto. La hoja de reglas no se pudo comprobar en esta tarea (sin acceso a la red). Lo que se sabe está corregido en `hero-realms-referencia.md`, sección 9.5, marcado como no verificado. No afecta al MVP.

## 3. Criterios

### CA-801 Orden de los efectos de una carta

- Cubre: P-01, RF-23, DR-34
- Dado S2-FB
- Cuando Ana juega Fire Bomb
- Entonces primero gana 8 C, después elige el campeón a aturdir (Orc Grunt o Man-at-Arms) y, cuando lo elige, roba el Gold de arriba de su mazo. No roba antes de elegir.

### CA-802 Varias habilidades automáticas, por orden de entrada en juego

- Cubre: P-02, RF-22, DR-12
- Dado S4 con un Orc Grunt de Ana en juego que entró antes este turno y ya usó su gasto
- Cuando Ana juega Spark
- Entonces se resuelve Spark (3 C y 1 descarte pendiente para Bruno) y después, solas y en este orden: el aliado de Orc Grunt (roba la carta de arriba de su mazo), porque Orc Grunt entró antes, y el aliado de Spark (2 C).

### CA-803 En la misma carta, el gasto antes que el aliado

- Cubre: P-02, RF-22
- Dado S4 con Orc Grunt en la mano de Ana en lugar de un Gold, y Ana ya jugó Spark (3 C, sin aliado todavía)
- Cuando Ana juega Orc Grunt
- Entonces se resuelven solos y en este orden: el aliado de Spark (2 C), que entró antes; el gasto de Orc Grunt (2 C, queda gastado); y el aliado de Orc Grunt (roba 1). Reserva: 7 C.

### CA-804 Una habilidad con elección espera entera

- Cubre: P-03, RF-22, RF-23, DR-34
- Dado S2-UG, con Street Thug de Ana en juego y Death Threat en su mano
- Cuando Ana juega Death Threat
- Entonces gana 1 C y roba 1 (habilidad principal, sin elección); el aliado (aturdir a un campeón objetivo) no se aplica solo y aparece como habilidad disponible. Al activarlo, Orc Grunt es el único objetivo válido: se elige solo y queda aturdido.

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
