# Criterios: mercado, compras y mercado agotado

Estado: v2 (T-005, revisado con H-11: CA-314 juega toda la mano antes de atacar). Datos: `00-datos-de-ejemplo.md`. Los criterios marcados **Propuesta** dependen de una decisión pendiente del humano (ver `huecos-de-reglas.md`).

Comprar sí se puede con cartas en la mano; atacar no (H-11). Los ataques de CA-309 a CA-314 se hacen con la mano ya jugada.

## Compras

### CA-301 Comprar una carta de la fila

- Cubre: DR-22, DR-23
- Dado S3, y Ana jugó Gold, Gold y Ruby (reserva 4 G)
- Cuando compra Rayla (coste 4, posición 5)
- Entonces la reserva queda en 0 G, Rayla va al descarte de Ana (que pasa de 5 a 6 cartas), Orc Grunt sale del mazo de mercado a la posición 5 y el mazo de mercado queda con 59 cartas.

### CA-302 Comprar no es jugar

- Cubre: DR-22
- Dado CA-301
- Cuando Ana mira sus jugadas disponibles
- Entonces Rayla no está en juego y su gasto y su aliado no se ofrecen.

### CA-303 Comprar gemas de fuego

- Cubre: DR-24
- Dado S3, y Ana jugó Gold, Gold y Ruby (reserva 4 G)
- Cuando compra una gema de fuego y después otra
- Entonces cada compra cuesta 2 G: la reserva pasa a 2 G y a 0 G, la pila de gemas pasa de 12 a 11 y a 10, y las dos gemas van al descarte de Ana. La fila no cambia.

### CA-304 Sin gemas en la pila

- Cubre: CL-03, DR-13, DR-24
- Dado S3-SG (pila de gemas en 0; Fire Gem en la mano de Ana en lugar de Ruby)
- Cuando Ana juega Gold, Gold y Fire Gem (4 G) e intenta comprar una gema
- Entonces la compra de gema no se ofrece y, si la envía, el servidor la rechaza. Si Ana sacrifica su Fire Gem (+3 C), la pila pasa a 1 y ya puede comprar una gema: reserva 2 G y pila 0.

## Modificadores de compra

### CA-305 La próxima acción va encima del mazo

- Cubre: DR-22
- Dado S3
- Cuando Ana juega Bribe (3 G; su aliado se activa con Street Thug) y compra Spark (1)
- Entonces Spark va encima del mazo de Ana (mazo: Spark, Gold, Dagger, Gold), no al descarte. La reserva queda en 2 G y Orc Grunt pasa a la posición 4.

### CA-306 Vale solo el último modificador

- Cubre: DR-16, CL-15, D-05 (D5)
- Dado S3
- Cuando Ana juega Bribe (modificador: próxima acción encima del mazo), después Deception (2 G, roba Gold; modificador: próxima carta a la mano) y compra Spark (1)
- Entonces Spark va a la mano de Ana, no encima del mazo: vale solo el modificador de Deception, el último activado. **Propuesta P-07:** si después compra Taxation (1), va al descarte: el modificador se consumió y el de Bribe no revive.

### CA-307 El último modificador no se aplica a la carta comprada

- Cubre: DR-16, CL-15
- Dado S3, y Ana juega primero Deception y después Bribe (vale el modificador de Bribe) y juega el resto de su mano (10 G)
- Cuando compra Rayla (campeón, 4) y después Spark (acción, 1)
- Entonces **Propuesta P-07:** Rayla va al descarte, porque Bribe solo afecta a acciones y el modificador de Deception no revive; el de Bribe sigue activo y Spark va encima del mazo. Reserva final 5 G.

### CA-308 El modificador caduca al final del turno

- Cubre: DR-16, DR-20
- Dado S3, y Ana jugó toda su mano (H-2), en este orden: Gold, Gold, Ruby, Deception (roba el Gold de arriba del mazo), ese Gold y Bribe al final, así que el último modificador activado es el de Bribe; no compró nada
- Cuando termina el turno y en su siguiente turno compra Spark
- Entonces **Propuesta P-07:** Spark va al descarte; el modificador de Bribe se perdió al terminar el turno anterior.

## Mercado agotado y multiplicador de daño

Secuencia común: S6, turno 39 de Ana (5 G, 4 C), FILA-Z con 1 carta en el mazo de mercado (Command), Bruno con 30 de vida y Darian (def 5) en juego.

### CA-309 Se agota el mercado

- Cubre: DR-05, DR-23, CL-02
- Dado S6, y Ana atacó a Darian con 2 C (Darian tiene 2 de daño)
- Cuando Ana compra Orc Grunt (3)
- Entonces Command pasa a la posición 3, el mazo de mercado queda vacío y el mercado está agotado: desde ese momento el multiplicador de daño es x2, y los dos jugadores lo ven. A Ana le quedan 2 G y 2 C.

### CA-310 Huecos que quedan vacíos

- Cubre: DR-05, DR-23, CL-02
- Dado CA-309
- Cuando Ana compra Influence (2, posición 2)
- Entonces la posición 2 queda vacía y la fila tiene 4 cartas (Profit, Command, Wolf Shaman, Hit Job). El mazo de mercado no se rehace con la pila de sacrificio: los huecos siguen vacíos el resto de la partida.

### CA-311 El daño anterior no se recalcula

- Cubre: DR-06, DR-31
- Dado CA-309 (Darian con 2 de daño hecho con x1)
- Cuando Ana ataca a Darian con sus 2 C restantes
- Entonces le hace 4 de daño (2 × 2); el daño total es 6 (los 2 anteriores no se duplican) y, como llega a su defensa de 5, Darian queda aturdido y va al descarte de Bruno.

### CA-312 Multiplicador contra el jugador

- Cubre: DR-06
- Dado CA-309
- Cuando Ana ataca a Bruno con sus 2 C restantes (Bruno no tiene guardias)
- Entonces Bruno recibe 4 de daño y queda con 26.

### CA-313 x3 desde el turno siguiente, también para la fatiga

- Cubre: DR-05, DR-06, DR-04, D-17, D-19
- Dado CA-311 (Bruno sigue con 30 de vida)
- Cuando empieza el turno 40 de Bruno
- Entonces el multiplicador pasa a x3 y la fatiga le hace 3 de daño (1 × 3): Bruno queda con 27.

### CA-314 Combate multiplicado por x3

- Cubre: CL-19, DR-06, DR-31
- Dado S6, turno 41 de Ana: la fatiga le hace 3 (24 → 21); Ana juega toda su mano (4 G y 2 C, como en CA-315), porque no puede atacar con cartas en la mano (H-11), y Bruno tiene en juego Rasmus (def 5) sin guardias
- Cuando Ana ataca a Rasmus con 2 C
- Entonces Rasmus recibe 6 de daño, que supera su defensa: queda aturdido y va al descarte de Bruno.

### CA-315 El multiplicador no afecta al oro, a la vida ganada ni a la reserva

- Cubre: DR-06
- Dado S6, turno 41 de Ana con x3 y 21 de vida tras la fatiga
- Cuando Ana juega Shortsword, Taxation, Gold, Gold y Tithe Priest
- Entonces su reserva muestra 4 G y 2 C (sin multiplicar) y el aliado de Taxation le da 6 de vida: queda con 27, no con 39.

### CA-316 El multiplicador se queda en x3

- Cubre: DR-05
- Dado CA-313
- Cuando empiezan los turnos 41, 42 y siguientes
- Entonces el multiplicador sigue en x3 hasta el final de la partida, y la fatiga hace 3 de daño en cada uno.
