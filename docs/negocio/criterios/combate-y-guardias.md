# Criterios: combate, aturdir y guardias

Estado: v2 (T-005, revisado con H-11). Datos: `00-datos-de-ejemplo.md`, situación S2 salvo que se indique otra. En S2, tras jugar su mano, Ana tiene 2 G y 10 C; Bruno tiene 25 de vida y en juego Orc Grunt (guardia, def 3), Man-at-Arms (guardia, def 4) y Wolf Shaman (def 4), preparados.

En todos los criterios de este archivo Ana ya jugó toda su mano antes de atacar, incluidas las cartas de prueba de S2-PR y la carta robada por Fire Bomb en S2-FB, porque no se puede atacar con cartas en la mano (H-11, CA-146). Revisados uno por uno: ninguno ataca con cartas en la mano.

El multiplicador de daño por mercado agotado está en `mercado.md` (CA-309 a CA-316).

## Criterios

### CA-201 Objetivos de ataque con guardias preparados

- Cubre: DR-32, DR-35
- Dado S2
- Cuando Ana pide sus jugadas de ataque
- Entonces solo puede atacar a Orc Grunt y a Man-at-Arms: los guardias no se protegen entre sí. No puede atacar a Bruno ni a Wolf Shaman, ni a su propio Tithe Priest.

### CA-202 Ataque al jugador protegido

- Cubre: DR-32, CL-11
- Dado S2
- Cuando Ana envía una jugada de atacar a Bruno con 5 C
- Entonces el servidor la rechaza, Bruno sigue con 25 de vida y Ana con 10 C.

### CA-203 Aturdir a un guardia

- Cubre: DR-31
- Dado S2
- Cuando Ana ataca a Orc Grunt con 3 C
- Entonces Orc Grunt recibe 3 de daño, que llega a su defensa: queda aturdido y va al descarte de Bruno. Ana queda con 7 C. Man-at-Arms sigue protegiendo: Bruno y Wolf Shaman siguen sin poder ser atacados.

### CA-204 Repartir el combate

- Cubre: DR-30, DR-31, DR-32
- Dado S2
- Cuando Ana ataca a Orc Grunt con 3, a Man-at-Arms con 4 y a Bruno con 3
- Entonces los dos guardias quedan aturdidos y van al descarte de Bruno; después del segundo aturdimiento Bruno y Wolf Shaman se pueden atacar; Bruno queda con 22 de vida y Ana con 0 C.

### CA-205 Daño menor que la defensa

- Cubre: CL-09, DR-31
- Dado S2
- Cuando Ana ataca a Man-at-Arms con 3 C
- Entonces Man-at-Arms tiene 3 de daño, no queda aturdido y sigue protegiendo; Ana queda con 7 C. Al terminar el turno de Ana el daño se borra: en el turno 14 de Bruno, Man-at-Arms tiene 0 de daño.

### CA-206 El daño se acumula dentro del turno

- Cubre: DR-31
- Dado CA-205 (Man-at-Arms con 3 de daño)
- Cuando Ana lo ataca otra vez con 1 C
- Entonces el daño llega a 4, igual a su defensa: queda aturdido y va al descarte de Bruno. Ana queda con 6 C.

### CA-207 Un guardia gastado no protege

- Cubre: DR-32, DR-14
- Dado S2-UG y S2-PR (el único guardia de Bruno es Orc Grunt; Ana tiene PRUEBA-Emboscada)
- Cuando Ana juega PRUEBA-Emboscada sobre Orc Grunt
- Entonces Orc Grunt queda gastado y deja de proteger: Ana puede atacar a Bruno y a Wolf Shaman con sus 10 C.

### CA-208 "Aturde al campeón objetivo" respeta a los guardias

- Cubre: DR-34, DR-32
- Dado S2-FB (Ana juega Fire Bomb)
- Cuando se resuelve "aturde a un campeón objetivo"
- Entonces Ana solo puede elegir Orc Grunt o Man-at-Arms (no Wolf Shaman ni su Tithe Priest). Si elige Man-at-Arms, queda aturdido sin gastar combate: Ana sigue con 11 C. Fire Bomb roba además el Gold de arriba de su mazo, que Ana debe jugar antes de atacar (H-11).

### CA-209 Un efecto sin objetivo ignora a los guardias

- Cubre: DR-33
- Dado S2-PR (Ana tiene PRUEBA-Terremoto)
- Cuando Ana la juega
- Entonces Orc Grunt, Man-at-Arms y Wolf Shaman quedan aturdidos y van al descarte de Bruno, aunque había guardias preparados. Tithe Priest, de Ana, no se ve afectado.

### CA-210 El daño directo ignora a los guardias

- Cubre: DR-33, DR-04
- Dado S2-F (Bruno con 25 de vida y dos guardias preparados, al comenzar su turno 40, multiplicador x1)
- Cuando se aplica la fatiga
- Entonces Bruno recibe 1 de daño y queda con 24: sus guardias no lo evitan.

### CA-211 No se puede atacar a uno mismo

- Cubre: DR-35
- Dado S2
- Cuando Ana envía una jugada de atacar a su propio Tithe Priest, o a sí misma
- Entonces el servidor la rechaza y el estado no cambia. **Propuesta P-09:** tampoco se puede elegir un campeón propio para "aturde a un campeón objetivo" (CA-808).

### CA-212 El campeón aturdido va al descarte de su dueño

- Cubre: CL-16, DR-31
- Dado S2-UG (el único guardia de Bruno es Orc Grunt; Bruno puso Wolf Shaman en juego en su turno 12)
- Cuando Ana ataca a Orc Grunt con 3 C, después a Wolf Shaman con 4 C y después a Bruno con 3 C
- Entonces Orc Grunt y Wolf Shaman quedan aturdidos y van al descarte de Bruno, y Bruno queda con 22 de vida. Wolf Shaman va al descarte como cualquier campeón, aunque haya entrado en el turno anterior. Nota: en 1 contra 1 un campeón no puede ser aturdido en el mismo turno en que su dueño lo puso en juego, porque solo el jugador activo ataca y no puede atacar a los suyos (petición @arquitecto sobre CL-16 en `trazabilidad.md`).
