# Criterios: partida libre

Estado: v1 (T-005). Datos: `00-datos-de-ejemplo.md`, situación S8. Cómo se sincronizan los dos juegos lo decide T-007 (DO-12); estos criterios piden solo el comportamiento visible. Los criterios marcados **Propuesta** dependen de una decisión pendiente del humano (ver `huecos-de-reglas.md`).

En S8 la partida se creó el 2026-03-01 a las 10:00 UTC y vence el 2026-03-03 a las 10:00 UTC. El último estado sincronizado es el final del turno 12 de Bruno: Ana 31 de vida, Bruno 28. En el turno 13, Ana tiene 5 C y Bruno no tiene guardias.

## Criterios

### CA-701 Jugar con el rival desconectado

- Cubre: RF-09b, CL-21, CL-14
- Dado S8, el 2026-03-02 a las 21:00 UTC, con el juego de Bruno cerrado
- Cuando Ana juega su turno 13, juega toda su mano, ataca a Bruno con 5 y termina el turno
- Entonces en el juego de Ana Bruno queda con 23 de vida, el turno pasa a Bruno y la partida muestra que hay un movimiento pendiente de envío. No hay pausa, cuenta atrás ni aviso de abandono.

### CA-702 Entrega del movimiento y repetición

- Cubre: RF-09b, RF-27, RF-27b
- Dado CA-701
- Cuando a las 22:00 UTC Bruno abre su juego con el de Ana también abierto
- Entonces el movimiento llega al juego de Bruno, su estado coincide con el de Ana (Bruno 23), Bruno puede ver el turno 13 repetido paso a paso (Ana juega sus cartas, ataca a Bruno: 5 de daño, 28 → 23, termina el turno) y después juega su turno 14.

### CA-703 Fin a las 48 horas: gana el que tiene más vida

- Cubre: RF-09, RF-30, D-20
- Dado S8, con los dos juegos abiertos y sin movimientos pendientes (Ana 31, Bruno 28)
- Cuando llega el 2026-03-03 a las 10:00 UTC
- Entonces la partida termina, Ana gana con motivo "límite de 48 horas" y los dos guardan el resultado.

### CA-704 Empate a las 48 horas

- Cubre: RF-09, RF-30
- Dado S8, pero con Bruno en 31 de vida (igual que Ana)
- Cuando llega el 2026-03-03 a las 10:00 UTC
- Entonces la partida termina en empate con motivo "límite de 48 horas".

### CA-705 Lista de partidas en curso

- Cubre: RF-09b, RF-32
- Dado S8, el 2026-03-02 a las 12:00 UTC
- Cuando Ana abre la lista de partidas en curso
- Entonces ve esta partida con su rival (Bruno), de quién es el turno y el tiempo que falta hasta las 48 horas (22 horas). No aparece en el historial de partidas terminadas.

### CA-706 Las 48 horas vencen con los juegos cerrados

- Cubre: RF-09, CL-20
- Dado S8, con los dos juegos cerrados desde el 2026-03-02 a las 20:00 UTC y sin movimientos pendientes
- Cuando Bruno abre la lista de partidas en curso el 2026-03-04 a las 09:00 UTC
- Entonces la partida termina con el último estado sincronizado (Ana 31, Bruno 28): Ana gana con motivo "límite de 48 horas". Cuando Ana abre su lista, ve el mismo resultado.

### CA-707 Un movimiento pendiente al vencer las 48 horas no cuenta

- Cubre: RF-09
- Dado S8, pero con Ana en 26 de vida en el último estado sincronizado (Bruno 28); el 2026-03-03 a las 09:30 UTC Ana juega su turno 13 y deja a Bruno en 23, con el juego de Bruno cerrado
- Cuando Bruno abre su juego a las 12:00 UTC, después del límite
- Entonces **Propuesta P-14:** el turno 13 no cuenta, porque no se entregó antes del límite. Los dos juegos usan el último estado sincronizado (Ana 26, Bruno 28) y gana Bruno con motivo "límite de 48 horas".

### CA-708 La desconexión no pausa la partida libre

- Cubre: RF-05, RF-09b
- Dado S8, con los dos juegos abiertos durante el turno 13 de Ana
- Cuando Bruno pierde la conexión
- Entonces Ana no ve cuenta atrás ni botones de Finalizar partida o Esperar; sigue jugando y, al terminar, su movimiento queda pendiente como en CA-701.

### CA-709 Sin límite por turno

- Cubre: RF-07, RF-09b
- Dado S8, el 2026-03-02 a las 12:00 UTC, en el turno 13 de Ana
- Cuando Ana deja el turno abierto 3 horas
- Entonces no pierde el turno y puede seguir jugándolo a las 15:00.

### CA-710 La mano y el mazo no salen del PC de cada jugador

- Cubre: RF-09b, DR-41, D-27
- Dado CA-702
- Cuando el juego de Bruno recibe el turno 13 de Ana
- Entonces recibe solo lo que Ana jugó o reveló en ese turno; la interfaz de Bruno nunca muestra la mano de Ana ni el orden de su mazo.

### CA-711 Deshacer en la partida libre

- Cubre: RF-28, RF-27b
- Dado S8, en el turno 13 de Ana
- Cuando Ana ataca a Bruno con 5, lo deshace y ataca con 3, y termina el turno
- Entonces el movimiento enviado a Bruno tiene un solo ataque de 3 (Bruno 28 → 25) y la repetición no muestra el ataque deshecho.
