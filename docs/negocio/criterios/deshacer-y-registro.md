# Criterios: registro del turno, repetición y deshacer

Estado: v4 (T-005; R1, CA-508, CA-509 y CA-514 corregidos por H-11: no se ataca con cartas en la mano; CA-518 corregido por H-12 cambiada en el cierre: sacrificar cualquier carta se puede deshacer). Solo son puntos sin retorno las acciones que modifican el mazo (robar, revelar, barajar) o la tienda (comprar de la fila), además de terminar el turno y la partida. Datos: `00-datos-de-ejemplo.md`, situación S7 salvo que se indique otra. En S7, Ana tiene en la mano Fire Gem, Gold, Command, Shortsword y Gold; 40 de vida; mazo Ruby, Gold, Dagger. Bruno tiene 35 de vida y Wolf Shaman (def 4) en juego, sin guardias. Gemas: 12. Mercado: FILA-A.

**Estado S7-J** (lo usan CA-508 y CA-509): sobre S7, Ana jugó toda su mano en su orden, también el Ruby que robó con Command (8 G, 5 C, vida 44), y sacrificó Fire Gem (8 C; pila de gemas 13). Como Command robó, nada de eso se puede deshacer (CA-504), salvo el sacrificio de Fire Gem, que es posterior.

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

- Cubre: CL-22, RF-28, DR-13, H-8, I-3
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
- Dado S7-J (Ana con la mano vacía y 8 C), y Ana atacó a Wolf Shaman con 2 (2 de daño) y otra vez con 2 (4 de daño: aturdido, al descarte de Bruno), quedando con 4 C
- Cuando pulsa deshacer una vez
- Entonces Wolf Shaman vuelve a la mesa de Bruno, preparado y con 2 de daño, y Ana vuelve a tener 6 C. Si deshace otra vez, Wolf Shaman queda con 0 de daño y Ana con 8 C.

### CA-509 Deshacer un ataque al jugador

- Cubre: RF-28
- Dado S7-J (Ana con la mano vacía y 8 C)
- Cuando ataca a Bruno con 5 (Bruno queda con 30) y pulsa deshacer
- Entonces Bruno vuelve a 35 y Ana a 8 C.

### CA-510 El ataque que termina la partida no se deshace

- Cubre: CL-26, DR-52, DR-03
- Dado S5, y Ana jugó toda su mano (4 G, 9 C) y ataca a Bruno con 6 C (Bruno queda en 0)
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

Secuencia común R1, sobre S7 (juega toda la mano antes de atacar, H-2 y H-11): Ana juega Gold, Gold, Shortsword y Fire Gem (4 G, 2 C); juega Command (6 G, 5 C, vida 40 → 44, roba Ruby); juega Ruby (8 G); sacrifica Fire Gem (8 C); ataca a Wolf Shaman con 2 y con 2 (aturdido; le quedan 4 C); ataca a Bruno con 4 (35 → 31); termina el turno con 8 G sin gastar. No le queda ningún gasto; con I-5, el aviso le recuerda que puede comprar y Ana confirma (CA-125).

### CA-514 Registro exacto del turno

- Cubre: RF-27
- Dado la secuencia R1
- Cuando Ana y Bruno miran el registro
- Entonces los dos ven, en este orden: Ana juega Gold (+1 G), Gold (+1 G), Shortsword (+2 C), Fire Gem (+2 G); juega Command (+2 G, +3 C, +4 V: 40 → 44, roba 1); juega Ruby (+2 G); sacrifica Fire Gem (+3 C, vuelve a la pila); ataca a Wolf Shaman (2 de daño); ataca a Wolf Shaman (2 de daño, aturdido, va al descarte de Bruno); ataca a Bruno (4 de daño, 35 → 31); termina el turno. Bruno ve "roba 1" sin saber qué carta robó Ana hasta que la juega (DR-41).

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

## Sacrificar otra carta

### CA-518 Sacrificar otra carta se puede deshacer

- Cubre: H-12, I-3, RF-28, DR-13, DR-50
- Dado S1-TO (mano Death Touch, Ruby, Profit, Tithe Priest, Fire Gem; Influence en el descarte; pila de sacrificio con 1 carta), y Ana jugó Ruby (2 G)
- Cuando juega Death Touch (2 C), sacrifica Influence de su descarte (pila de sacrificio 1 → 2) y pulsa deshacer
- Entonces la jugada de Death Touch se deshace con su elección: Death Touch vuelve a su mano, Influence vuelve a su descarte, la pila de sacrificio vuelve a 1 y la reserva a 2 G y 0 C. Si deshace otra vez, Ruby vuelve a la mano y la reserva queda en 0 G. Lo mismo vale si sacrifica Fire Gem de su mano: la gema va a la pila de gemas (12 → 13) y al deshacer vuelve a la mano de Ana (pila 12). Si después del sacrificio Ana roba o compra de la fila, ya no puede deshacer el sacrificio (CA-504, CA-506).
