# Criterios: vida, fatiga, fin de partida y récords

Estado: v1 (T-005). Datos: `00-datos-de-ejemplo.md`. El fin por 48 horas está en `partida-libre.md` y el fin por abandono en `partida-y-red.md`.

## Vida

### CA-401 Tope de vida

- Cubre: DR-02, CL-08, D-05 (D1)
- Dado S5 (Ana con 47 de vida y Tithe Priest, Imperial, en juego)
- Cuando Ana juega Taxation y se activa su aliado (+6 V)
- Entonces la vida de Ana queda en 50, su vida inicial, no en 53.

### CA-402 Ganar vida estando en el tope

- Cubre: DR-02
- Dado CA-401 (Ana con 50 de vida)
- Cuando usa el gasto de Tithe Priest eligiendo +1 V por cada campeón suyo en juego (1)
- Entonces su vida sigue en 50 y Tithe Priest queda gastado.

## Derrota

### CA-403 Vida a 0 en el turno del rival

- Cubre: DR-03, CL-07, RF-30
- Dado S5, y Ana jugó toda su mano (4 G, 9 C) sin usar el gasto de Tithe Priest
- Cuando ataca a Bruno con 6 C
- Entonces Bruno queda con 0 de vida y la partida termina al instante: Ana no puede usar sus 3 C restantes ni el gasto de Tithe Priest, y no se resuelve nada pendiente. Ana ve "victoria" y Bruno "derrota", los dos con motivo "vida a 0".

### CA-404 Vida por debajo de 0

- Cubre: DR-03
- Dado S5, y Ana jugó toda su mano
- Cuando ataca a Bruno con los 9 C de una vez
- Entonces la vida de Bruno queda en 0 o menos (6 − 9 = −3) y pierde igual que en CA-403. Cómo se muestra una vida negativa lo decide el cliente.

### CA-405 Ninguna jugada después del fin

- Cubre: DR-03, DR-52, CL-11
- Dado CA-403
- Cuando Ana envía cualquier jugada (atacar, comprar, deshacer o terminar turno)
- Entonces el servidor la rechaza y el resultado no cambia.

### CA-406 Derrota por fatiga al comenzar el turno

- Cubre: DR-03, DR-04
- Dado S6-N, con Bruno en 1 de vida al terminar el turno 39 de Ana
- Cuando empieza el turno 40 de Bruno y la fatiga le hace 1 de daño
- Entonces Bruno queda con 0 y pierde al instante, sin llegar a jugar; Ana gana con motivo "vida a 0".

## Fatiga

### CA-407 Fatiga desde el turno 40, siempre 1

- Cubre: DR-04, D-18
- Dado S6-N (mercado no agotado, multiplicador x1; Ana con 24 de vida y Bruno con 30, sin más daño entre turnos)
- Cuando se juegan los turnos 39, 40, 41 y 42
- Entonces en el turno 39 Ana no recibe fatiga; al comenzar el turno 40 Bruno recibe 1 (queda con 29); al comenzar el 41 Ana recibe 1 (queda con 23); al comenzar el 42 Bruno recibe 1 (queda con 28). El daño no aumenta.

## Motivos y resultado

### CA-408 Lista cerrada de motivos

- Cubre: RF-30
- Dado cualquier partida terminada
- Cuando los dos jugadores ven la pantalla de fin
- Entonces el motivo es exactamente uno de: "vida a 0" (CA-403), "rendición" (CA-021), "abandono del rival" (CA-015, CA-016) o "límite de 48 horas" (CA-703). El resultado es victoria o derrota para cada uno, o empate solo con el límite de 48 horas (CA-704).

### CA-409 La partida que se corta sin resultado

- Cubre: RF-30, CL-14, D-25
- Dado una partida con tiempo en la que la anfitriona Ana cierra el juego (CA-019)
- Cuando Ana y Bruno vuelven a abrir el juego
- Entonces ninguno de los dos tiene un resultado guardado de esa partida: no es uno de los motivos de RF-30.

### CA-410 Guardar el resultado

- Cubre: RF-31
- Dado CA-403, en una partida con tiempo de 1 minuto con la configuración del MVP
- Cuando la partida termina
- Entonces Ana y Bruno guardan cada uno en su PC un resultado con: el mismo identificador de partida (generado por el servidor), fecha de inicio y de fin, los dos jugadores (nombre e identificador), ganadora Ana, motivo "vida a 0", tipo "con tiempo, 1 minuto", la configuración (fila de 5, mazo genérico, 50 de vida) y la versión de los datos de cartas.

### CA-411 Historial

- Cubre: RF-32
- Dado que Ana terminó la partida de CA-410 y antes había perdido otra contra Bruno por rendición
- Cuando abre su historial
- Entonces ve las dos partidas terminadas, cada una con rival, resultado, motivo y fecha. Las partidas libres que siguen en curso no aparecen ahí, sino en la lista de partidas en curso (CA-705).
