# Criterios: registro del turno, repetición y deshacer

Estado: v2 (T-005; R1, CA-511 y CA-514 corregidos por H-2: hay que jugar toda la mano antes de terminar el turno). Datos: `00-datos-de-ejemplo.md`, situación S7 salvo que se indique otra. En S7, Ana tiene en la mano Fire Gem, Gold, Command, Shortsword y Gold; 40 de vida; mazo Ruby, Gold, Dagger. Bruno tiene 35 de vida y Wolf Shaman (def 4) en juego, sin guardias. Gemas: 12. Mercado: FILA-A.

## Deshacer

### CA-501 Deshacer la última acción

- Cubre: RF-28
- Dado S7
- Cuando Ana juega Gold (1 G) y pulsa deshacer
- Entonces Gold vuelve a su mano y la reserva vuelve a 0 G. Bruno ve que la jugada se deshizo.

### CA-502 Deshacer varias veces

- Cubre: RF-28
- Dado S7, y Ana jugó Gold, Gold y Shortsword (2 G, 2 C)
- Cuando pulsa deshacer tres veces
- Entonces el estado es exactamente el del comienzo del turno: las cinco cartas en la mano, 0 G y 0 C. Un cuarto deshacer no está disponible.

### CA-503 Deshacer el sacrificio de una gema de fuego

- Cubre: CL-22, RF-28, DR-13
- Dado S7, y Ana jugó Gold, Gold, Shortsword y Fire Gem (4 G, 2 C) y sacrificó Fire Gem (5 C; pila de gemas 13)
- Cuando pulsa deshacer
- Entonces Fire Gem vuelve a estar en juego, la reserva vuelve a 4 G y 2 C y la pila de gemas a 12.

### CA-504 Robar es un punto sin retorno

- Cubre: CL-23, DR-50
- Dado S7, y Ana jugó Gold (1 G)
- Cuando juega Command (2 G, 3 C, 4 V y roba Ruby) y quiere deshacer
- Entonces deshacer no está disponible: ni Command ni el Gold anterior se pueden deshacer. Ana tiene 3 G, 3 C y 44 de vida. Si después juega Ruby (5 G), sí puede deshacer esa jugada: Ruby vuelve a la mano y la reserva a 3 G.

### CA-505 Barajar es un punto sin retorno

- Cubre: DR-50, DR-21
- Dado S7-M (mazo de Ana vacío y descarte de 8 cartas)
- Cuando Ana juega Command
- Entonces se baraja el descarte de 8 como mazo nuevo, Ana roba 1 y no puede deshacer Command ni nada anterior.

### CA-506 Comprar de la fila es un punto sin retorno

- Cubre: CL-24, DR-50
- Dado S7, y Ana jugó Gold, Gold, Shortsword y Fire Gem (4 G)
- Cuando compra Rayla (4) y Orc Grunt sale a la posición 5
- Entonces no puede deshacer la compra ni nada anterior.

### CA-507 Comprar una gema de fuego se puede deshacer

- Cubre: DR-51, RF-28
- Dado S7, y Ana jugó Gold, Gold, Shortsword y Fire Gem (4 G)
- Cuando compra una gema (2 G; pila 11) y pulsa deshacer
- Entonces la reserva vuelve a 4 G, la pila de gemas a 12 y la gema comprada ya no está en su descarte.

### CA-508 Deshacer un ataque que aturdió a un campeón

- Cubre: CL-25, RF-28, DR-31
- Dado CA-503 sin deshacer (Ana con 5 C), y Ana atacó a Wolf Shaman con 2 (2 de daño) y otra vez con 2 (4 de daño: aturdido, al descarte de Bruno), quedando con 1 C
- Cuando pulsa deshacer una vez
- Entonces Wolf Shaman vuelve a la mesa de Bruno, preparado y con 2 de daño, y Ana vuelve a tener 3 C. Si deshace otra vez, Wolf Shaman queda con 0 de daño y Ana con 5 C.

### CA-509 Deshacer un ataque al jugador

- Cubre: RF-28
- Dado CA-503 sin deshacer (Ana con 5 C)
- Cuando ataca a Bruno con 5 (Bruno queda con 30) y pulsa deshacer
- Entonces Bruno vuelve a 35 y Ana a 5 C.

### CA-510 El ataque que termina la partida no se deshace

- Cubre: CL-26, DR-52, DR-03
- Dado S5, y Ana ataca a Bruno con 6 C (Bruno queda en 0)
- Cuando pulsa deshacer
- Entonces no puede: la partida ya terminó (CA-403).

### CA-511 Terminar el turno no se deshace

- Cubre: DR-52, DR-53
- Dado S7, y Ana jugó toda su mano, también el Ruby que robó con Command (H-2, CA-136), y terminó su turno
- Cuando, durante el turno de Bruno o al comenzar su siguiente turno, Ana quiere deshacer
- Entonces deshacer no está disponible: no se puede deshacer nada de un turno anterior.

### CA-512 Solo el jugador activo deshace

- Cubre: DR-53, CL-11
- Dado S7, y Ana jugó Gold
- Cuando Bruno envía una jugada de deshacer durante el turno de Ana
- Entonces el servidor la rechaza y la jugada de Ana sigue hecha.

### CA-513 Deshacer no devuelve el tiempo

- Cubre: RF-28
- Dado S7, partida con tiempo de 1 minuto, y Ana usó 25 segundos para jugar Gold, Gold y Shortsword
- Cuando deshace las tres jugadas
- Entonces le siguen quedando 35 segundos, no 60.

## Registro y repetición

Secuencia común R1, sobre S7 (juega toda la mano, H-2): Ana juega Gold, Gold, Shortsword y Fire Gem (4 G, 2 C); sacrifica Fire Gem (5 C); ataca a Wolf Shaman con 2 y con 2 (aturdido; le queda 1 C); ataca a Bruno con 1 (Bruno queda con 34); juega Command (6 G, 3 C, vida 40 → 44, roba Ruby); juega Ruby (8 G); ataca a Bruno con 3 (34 → 31); termina el turno con 8 G sin gastar, confirmando el aviso (CA-125).

### CA-514 Registro exacto del turno

- Cubre: RF-27
- Dado la secuencia R1
- Cuando Ana y Bruno miran el registro
- Entonces los dos ven, en este orden: Ana juega Gold (+1 G), Gold (+1 G), Shortsword (+2 C), Fire Gem (+2 G); sacrifica Fire Gem (+3 C, vuelve a la pila); ataca a Wolf Shaman (2 de daño); ataca a Wolf Shaman (2 de daño, aturdido, va al descarte de Bruno); ataca a Bruno (1 de daño, 35 → 34); juega Command (+2 G, +3 C, +4 V: 40 → 44, roba 1); juega Ruby (+2 G); ataca a Bruno (3 de daño, 34 → 31); termina el turno. Bruno ve "roba 1" sin saber qué carta robó Ana hasta que la juega (DR-41).

### CA-515 Descartes y vida en el registro

- Cubre: RF-27, RF-26
- Dado S4 y CA-132 (Bruno descarta los dos Gold al comenzar su turno 16)
- Cuando los dos miran el registro
- Entonces aparece que Ana jugó Spark y Elven Curse y que Bruno recibió 2 descartes; y en el turno 16, que Bruno descartó Gold y Gold. La vida ganada o perdida en cada turno también aparece con su valor (por ejemplo, la fatiga de CA-313: Bruno 30 → 27).

### CA-516 Repetición del turno del rival en una partida con tiempo

- Cubre: RF-27b
- Dado la secuencia R1, en una partida con tiempo
- Cuando Ana juega su turno
- Entonces Bruno ve cada jugada mientras ocurre; cuando Ana termina el turno, Bruno puede ver el turno repetido paso a paso, en el orden de CA-514. Ver la petición 4 de `trazabilidad.md` (RF-27b): esta lectura, en vivo y además repetible al terminar, está pendiente de que el Arquitecto la aclare en el diseño.

### CA-517 Las jugadas deshechas no aparecen en la repetición

- Cubre: RF-27b, RF-28
- Dado la secuencia R1, con un cambio al principio: Ana jugó Gold, lo deshizo y lo volvió a jugar
- Cuando Bruno ve la repetición
- Entonces la repetición muestra un solo "Ana juega Gold" al principio, sin la jugada deshecha ni el deshacer.
