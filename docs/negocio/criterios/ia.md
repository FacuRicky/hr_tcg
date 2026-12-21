# Criterios: datos en JSON, motor sin interfaz e IA básica

Estado: v3 (T-005, revisado con H-8 a H-13). Datos: `00-datos-de-ejemplo.md`, situación S9 salvo que se indique otra. Los criterios marcados **Propuesta** dependen de una decisión pendiente del humano (ver `huecos-de-reglas.md`).

Con H-8 el gasto es manual para todos: la IA decide usarlo y, según RF-42, usa siempre todos sus gastos y nunca los autosacrificios. Con H-12 y la propuesta P-12, tampoco acepta los "puedes sacrificar" de otra carta. Los aliados se le aplican solos, como a cualquier jugador (H-7). Juega toda su mano, incluidas las cartas robadas, antes de atacar (H-11). La marca "orden importa" (H-13) no la afecta: no usa el botón "Jugar todas". El orden exacto de sus jugadas es la propuesta P-15.

En S9 juega la IA en el turno 8 con Gold, Ruby, Influence, Shortsword y Elven Curse (6 G, 8 C). Ana tiene 30 de vida y en juego Man-at-Arms (guardia, def 4), Orc Grunt (guardia, def 3) y Tithe Priest (def 3). Fila: FILA-A (Taxation 1, Bribe 3, Death Cultist 2, Spark 1, Rayla 4), con Orc Grunt, Influence y Wolf Shaman arriba del mazo de mercado. Gemas: 12.

## Datos y motor

### CA-601 Cambiar el valor de una carta sin recompilar

- Cubre: RF-40
- Dado el JSON de cartas con Taxation de coste 1
- Cuando se cambia su coste a 2 en el JSON y se abre una partida nueva, sin recompilar
- Entonces Taxation cuesta 2: con 1 G no se puede comprar y con 2 G sí, y la reserva queda en 0.

### CA-602 Cambiar la configuración de partida sin recompilar

- Cubre: RF-40, RF-11, DR-02
- Dado el JSON de configuración con vida inicial 60
- Cuando empieza una partida nueva
- Entonces Ana y Bruno empiezan con 60 de vida y su tope de vida es 60.

### CA-603 Partida completa sin interfaz y determinista

- Cubre: RF-41, RNF-04
- Dado la configuración del MVP, la semilla 1234 y una lista fija de jugadas que lleva la partida hasta el final
- Cuando el motor la juega dos veces sin interfaz
- Entonces las dos ejecuciones producen el mismo estado final (mismo JSON serializado) y el mismo ganador.

### CA-604 Guardar y restaurar a mitad de partida

- Cubre: RF-41, RNF-04
- Dado CA-603
- Cuando se guarda el estado después de la jugada 50, se restaura y se siguen aplicando las mismas jugadas
- Entonces el estado final es el mismo que sin interrumpir.

### CA-605 Simulador

- Cubre: RF-41, RF-42
- Dado el simulador con la IA básica en los dos lugares
- Cuando juega 1.000 partidas con las semillas 1 a 1.000
- Entonces todas terminan con uno de los motivos de RF-30, sin errores ni bloqueos, y repetir una semilla da el mismo resultado.

## IA básica

### CA-606 Juega toda la mano y sus habilidades

- Cubre: RF-42, RF-23, H-8
- Dado S9
- Cuando la IA juega su turno
- Entonces juega las cinco cartas en el orden de su mano: reserva 6 G y 8 C. El descarte de Elven Curse elige a Ana solo (único rival) y Ana queda con 1 descarte pendiente. La IA no usa el autosacrificio de Influence y no tiene gastos que usar (no tiene campeones en juego).

### CA-607 Compra la carta más cara que puede pagar

- Cubre: RF-42
- Dado CA-606 (6 G)
- Cuando la IA compra
- Entonces compra Rayla (4) y queda con 2 G; Orc Grunt pasa a la posición 5. Después compra Death Cultist (2), porque las cartas de la fila van antes que la gema del mismo coste, y queda con 0 G; Influence pasa a la posición 3. La fila queda: Taxation, Bribe, Influence, Spark, Orc Grunt.

### CA-608 Desempate por la carta más a la izquierda

- Cubre: RF-42, D-26
- Dado S9-E (la IA tiene 7 G y 2 C)
- Cuando la IA compra
- Entonces compra Rayla (4) y queda con 3 G; Orc Grunt pasa a la posición 5. Con dos cartas de coste 3 (Bribe en la posición 2 y Orc Grunt en la 5) compra Bribe, la de más a la izquierda, y queda con 0 G; Influence pasa a la posición 2.

### CA-609 Ataca primero a los guardias que puede aturdir

- Cubre: RF-42, DR-32, H-11
- Dado CA-607 (la IA tiene 8 C y la mano vacía)
- Cuando la IA ataca
- Entonces ataca a Man-at-Arms con 4 (aturdido), después a Orc Grunt con 3 (aturdido) y pone el combate restante, 1, contra Ana: Ana queda con 29. No ataca a Tithe Priest. No ataca antes de jugar toda su mano (H-11).

### CA-610 Combate que no alcanza para ningún guardia

- Cubre: RF-42
- Dado CA-608 (la IA tiene 2 C; los guardias de Ana tienen defensa 4 y 3)
- Cuando la IA ataca
- Entonces **Propuesta P-11:** la IA no ataca y pierde sus 2 C al terminar el turno, porque no puede aturdir a ningún guardia y los guardias le impiden atacar a Ana.

### CA-611 Elecciones de la IA

- Cubre: RF-42, RF-23, H-12
- Dado que la IA tiene Street Thug en juego y juega Death Touch
- Cuando resuelve las elecciones
- Entonces en el gasto de Street Thug elige la primera opción en el orden que da el servidor. **Propuesta P-12 (cambiada por H-12):** en Death Touch rechaza el sacrificio y no sale ninguna carta de su mano ni de su descarte; gana solo los 2 C. Ante otros efectos opcionales que no sacrifican (por ejemplo, "puedes robar 1" de Elven Gift), acepta.

### CA-612 La IA es determinista

- Cubre: RF-42, RNF-04
- Dado S9 con la misma semilla
- Cuando se juega dos veces el turno de la IA
- Entonces las dos veces hace las mismas jugadas en el mismo orden (CA-606, CA-607 y CA-609).

### CA-615 La IA usa el gasto de un campeón en cuanto lo juega

- Cubre: RF-42, H-8
- Dado S9-G (mano de la IA: Gold, Ruby, Influence, Street Thug, Elven Curse)
- Cuando la IA juega su turno
- Entonces, en este orden: Gold (1 G), Ruby (3 G), Influence (6 G), Street Thug, y en seguida activa su gasto y toma la primera opción en el orden que da el servidor; después juega Elven Curse (6 C, sin aliado: Street Thug es del Guild). Con el orden de opciones de CA-121 (+1 G antes que +2 C), la reserva final es 7 G y 6 C y Street Thug queda gastado. **Propuesta P-15** para el momento del gasto.

### CA-616 La IA no se detiene por la marca y no sacrifica

- Cubre: RF-42, H-11, H-12, H-13, H-7
- Dado S9-DT (mano de la IA: Death Touch, Ruby, Influence, Shortsword, Elven Curse)
- Cuando la IA juega su turno
- Entonces juega las cinco cartas en el orden de su mano aunque Death Touch lleva la marca: Death Touch (2 C; **Propuesta P-12:** rechaza el sacrificio), Ruby (2 G), Influence (5 G; con Influence en juego se aplica solo el aliado de Death Touch, +2 C), Shortsword (6 C) y Elven Curse (12 C; Ana con 1 descarte pendiente). Con la mano vacía compra Rayla (4; quedan 1 G) y Taxation (1, la de más a la izquierda entre las de coste 1; quedan 0 G). Después ataca a Man-at-Arms con 4 y a Orc Grunt con 3 (los dos aturdidos) y a Ana con 5: Ana queda con 25.

## Jugar contra la IA

### CA-613 Empezar una partida contra la IA

- Cubre: RF-43, D-22
- Dado que Ana está en el menú, sin red
- Cuando elige jugar contra la IA
- Entonces empieza una partida en su PC sin pedir código de invitación ni conexión, con el mismo servidor de partida en memoria, y la IA juega sus turnos sola.

### CA-614 La IA solo ve su vista filtrada

- Cubre: RF-43, DR-41
- Dado CA-613
- Cuando la IA decide su turno
- Entonces recibe la misma vista filtrada que recibiría un jugador humano en su lugar: no ve la mano de Ana, el orden de ningún mazo ni la semilla.
