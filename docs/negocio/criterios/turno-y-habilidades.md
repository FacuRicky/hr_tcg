# Criterios: preparación, turno y habilidades

Estado: v2 (T-005, corregido con las aclaraciones H-1 a H-7 del humano). Datos: `00-datos-de-ejemplo.md`. Los criterios marcados **Propuesta** dependen de una decisión pendiente del humano (ver `huecos-de-reglas.md`). Las aclaraciones H-1 a H-7 están en `huecos-de-reglas.md`, sección 0; H-7 sigue pendiente de confirmar.

Resumen de H-1 a H-7: solo actúa el jugador activo; hay que jugar toda la mano antes de terminar el turno; los efectos de arriba de cada carta se aplican solos al jugarla; el gasto y el sacrificio (acciones accionables) son siempre manuales y opcionales; los aliados se aplican solos (H-7); la mano siguiente se roba al terminar el turno propio.

## Preparación

### CA-101 Mercado al empezar

- Cubre: RF-10
- Dado una partida nueva con largo de fila 5 y semilla 1234
- Cuando el servidor prepara la partida
- Entonces el mazo de mercado tiene 80 cartas barajadas, pone boca arriba las 5 primeras (FILA-0: Profit, Death Cultist, Man-at-Arms, Spark, Street Thug) y quedan 75 en el mazo de mercado; la pila de gemas de fuego tiene 16, visibles para los dos.

### CA-102 Largo de fila configurable

- Cubre: RF-10, RF-40
- Dado una configuración de partida con largo de fila 6
- Cuando el servidor prepara la partida
- Entonces la fila tiene 6 cartas boca arriba y el mazo de mercado 74.

### CA-103 Mazo y vida iniciales

- Cubre: RF-11
- Dado la configuración del MVP
- Cuando empieza la partida de S0
- Entonces Ana y Bruno tienen cada uno 50 de vida (máximo 50) y un mazo de 10 cartas: 7 Gold, 1 Ruby, 1 Dagger y 1 Shortsword.

### CA-104 Sorteo y manos iniciales

- Cubre: RF-12, D-15
- Dado S0, con el sorteo a favor de Ana
- Cuando empieza la partida
- Entonces Ana juega el turno 1 con 3 cartas en la mano (Gold, Gold, Ruby) y Bruno tiene 5 (Gold, Gold, Gold, Shortsword, Gold). Con la misma semilla el sorteo da siempre el mismo resultado; los dos ven quién empieza.

## Fase principal

### CA-105 Cualquier orden

- Cubre: RF-20
- Dado S1
- Cuando Ana juega Gold, compra Taxation (1 G), juega Ruby y Profit y después compra Spark (1 G)
- Entonces todas las jugadas se aceptan en ese orden: tras la última, la reserva es 3 G (1 − 1 + 2 + 2 − 1) y 4 C (aliado de Profit).

### CA-106 Oro y combate visibles

- Cubre: RF-21, DR-01
- Dado S1
- Cuando Ana juega Gold, Ruby y Profit
- Entonces ve en todo momento su reserva: 1 G, luego 3 G, luego 5 G y 4 C. Bruno ve los mismos valores.

### CA-107 Jugar acciones y objetos

- Cubre: DR-10, H-3
- Dado S1
- Cuando Ana juega Ruby
- Entonces no paga nada, gana 2 G al momento y Ruby queda en su zona de juego hasta el final del turno.

### CA-108 El campeón entra preparado y se queda

- Cubre: DR-10, DR-11
- Dado S1
- Cuando Ana juega Tithe Priest
- Entonces Tithe Priest entra preparado, su gasto se puede usar en ese mismo turno y, al terminar el turno, Tithe Priest sigue en juego (no va al descarte).

### CA-109 El gasto se usa una vez y gasta al campeón

- Cubre: DR-11, RF-23, H-4
- Dado S1
- Cuando Ana activa a mano el gasto de Street Thug y elige +2 C
- Entonces la reserva gana 2 C, Street Thug queda gastado y su gasto ya no se ofrece como jugada en este turno.

### CA-110 Preparar permite usar el gasto otra vez

- Cubre: DR-11, H-4, H-7
- Dado S5-RT, y Ana usó el gasto de Tithe Priest eligiendo +1 G (Tithe Priest gastado)
- Cuando juega Rally the Troops (su aliado se cumple con Tithe Priest, que es Imperial)
- Entonces gana 5 C y 5 V (su vida pasa de 47 a 50, no a 52, por el tope de DR-02), el aliado se aplica solo y prepara a Tithe Priest (único campeón propio: se elige solo) y Ana puede volver a usar su gasto a mano en este mismo turno.

### CA-111 Preparar un campeón que no usó su gasto

- Cubre: CL-10, DR-11, H-4
- Dado S5-RT, y Ana todavía no usó el gasto de Tithe Priest
- Cuando juega Rally the Troops
- Entonces Tithe Priest sigue preparado, el efecto de preparar no tiene consecuencia y Ana puede usar el gasto una sola vez.

## Habilidades de aliado

### CA-112 Aliado automático

- Cubre: RF-22, DR-12, H-7
- Dado S1 (Street Thug, del Guild, está en juego)
- Cuando Ana juega Profit
- Entonces gana 2 G y, sin pulsar nada más, gana 4 C del aliado de Profit. El gasto de Street Thug no se usa solo: sigue disponible (H-4). Depende de H-7, pendiente de confirmar.

### CA-113 Aliado con un campeón gastado

- Cubre: DR-12
- Dado S1, y Ana ya usó el gasto de Street Thug (gastado)
- Cuando juega Profit
- Entonces el aliado de Profit se activa igual: Street Thug cuenta aunque esté gastado.

### CA-114 El orden de juego no importa para el aliado

- Cubre: DR-12
- Dado S4
- Cuando Ana juega Spark (3 C; todavía no hay otra carta Wild) y después Elven Curse
- Entonces al entrar Elven Curse se activan los dos aliados: Spark da 2 C y Elven Curse 3 C. Reserva final: 14 C (3 + 6 + 2 + 3).

### CA-115 Aliado una vez por turno por carta

- Cubre: DR-12
- Dado S3
- Cuando Ana juega Bribe (su aliado se activa con Street Thug) y después Deception
- Entonces el aliado de Bribe no se activa una segunda vez; solo se activa el de Deception.

### CA-116 Sin aliado no hay efecto

- Cubre: DR-12
- Dado S2
- Cuando Ana juega Dark Energy
- Entonces gana 7 C y no roba: no tiene otra carta Necros en juego (Tithe Priest es Imperial).

## Habilidades de sacrificio

### CA-117 El sacrificio es manual

- Cubre: RF-22, DR-13, D-24, H-4
- Dado S1
- Cuando Ana juega Fire Gem
- Entonces gana 2 G y la gema queda en juego; el sacrificio no se aplica solo, aparece como jugada disponible.

### CA-118 Sacrificar la gema de fuego

- Cubre: DR-13
- Dado CA-117
- Cuando Ana sacrifica Fire Gem
- Entonces gana 3 C y la gema vuelve a la pila de gemas, que pasa de 12 a 13. La pila de sacrificio no cambia (sigue con 1 carta).

### CA-119 Sacrificada por otro efecto

- Cubre: DR-13, RF-23
- Dado S1-TO (Death Touch en la mano en lugar de Gold)
- Cuando Ana juega Death Touch (2 C) y elige sacrificar Influence de su descarte
- Entonces Influence va a la pila de sacrificio (pasa a 2 cartas) y su sacrificio (+3 C) no se aplica: la reserva queda en 2 C. Si en cambio elige Fire Gem de su mano, la gema vuelve a la pila de gemas (13) y tampoco da 3 C.

### CA-120 Rechazar un efecto opcional

- Cubre: RF-23
- Dado S1-TO
- Cuando Ana juega Death Touch y rechaza sacrificar
- Entonces gana 2 C, no sale ninguna carta de su mano ni de su descarte y el turno sigue.

## Elecciones

### CA-121 Solo opciones válidas

- Cubre: RF-23
- Dado S1
- Cuando Ana activa el gasto de Street Thug
- Entonces ve exactamente dos opciones, +1 G y +2 C, y debe elegir una.

### CA-122 Única opción obligatoria

- Cubre: RF-23, D-05 (D7)
- Dado S4
- Cuando Ana juega Spark
- Entonces el efecto "un rival elegido descarta 1" elige a Bruno solo, porque es el único rival, sin pedirle nada a Ana.

### CA-123 Efecto sin objetivo válido

- Cubre: DR-15, CL-06
- Dado S1-DT (Death Threat en la mano en lugar de Ruby; Bruno no tiene campeones)
- Cuando Ana juega Death Threat
- Entonces gana 1 C y roba el Gold de arriba de su mazo; el aliado (aturdir a un campeón objetivo) no tiene objetivo y no hace nada; la jugada no es un error.

### CA-124 Gastar por efecto no activa el gasto

- Cubre: DR-14, DR-20
- Dado S2-PR, y Ana juega PRUEBA-Emboscada sobre Orc Grunt
- Cuando Orc Grunt queda gastado
- Entonces Bruno no gana los 2 C del gasto de Orc Grunt; al terminar el turno de Ana, Orc Grunt sigue gastado (Ana solo prepara sus campeones), así que Bruno no puede usar su gasto en el turno 14. Orc Grunt se prepara al final del turno 14 de Bruno.

## Fin de turno

### CA-125 Avisos antes de terminar

- Cubre: RF-24, D-05 (D9), H-4
- Dado S1, y Ana jugó toda su mano (Gold, Ruby, Profit, Tithe Priest y Fire Gem: reserva 7 G y 4 C) sin usar ninguna acción accionable
- Cuando pulsa terminar turno
- Entonces el juego le avisa de que le quedan sin usar los gastos de Street Thug y Tithe Priest y el sacrificio de Fire Gem, 4 C sin gastar y cartas que puede comprar, y le pide confirmación. Si cancela, sigue en su turno sin cambios; si confirma, el turno termina.

### CA-126 Sin avisos cuando no queda nada

- Cubre: RF-24
- Dado S1, y Ana jugó toda su mano, usó el gasto de Street Thug (+2 C) y el de Tithe Priest (+2 V, vida 40), sacrificó Fire Gem, compró Rayla (4) y Bribe (3) y atacó a Bruno con 9 C (Bruno queda en 32)
- Cuando pulsa terminar turno
- Entonces el turno termina sin aviso: tiene 0 G, 0 C y ninguna habilidad sin usar.

### CA-127 Fase de descarte

- Cubre: DR-20, DR-01, RF-25
- Dado CA-126
- Cuando se aplica la fase de descarte
- Entonces Gold, Ruby y Profit van al descarte, que queda con 11 cartas (6 + Rayla + Bribe + esas 3); Street Thug y Tithe Priest siguen en juego y se preparan; Fire Gem no está (volvió a la pila de gemas).

### CA-128 Fase de robo

- Cubre: DR-21, RF-25
- Dado S0, al terminar el turno 1 de Ana
- Cuando se aplica la fase de robo
- Entonces Ana roba Gold, Dagger, Gold, Gold y Shortsword, su mazo queda con 2 cartas y el turno pasa a Bruno.

### CA-129 Barajar el descarte al robar

- Cubre: DR-21, RF-25
- Dado S0, al terminar el turno 3 de Ana (mazo de 2, descarte de 10)
- Cuando roba 5
- Entonces roba los 2 Gold del mazo, baraja las 10 cartas del descarte como mazo nuevo y roba 3 más: mano de 5, mazo de 7, descarte vacío.

### CA-130 Robar con mazo y descarte vacíos

- Cubre: CL-01, DR-21
- Dado S7-V (mazo y descarte de Ana vacíos)
- Cuando Ana juega Command
- Entonces gana 2 G, 3 C y 4 V (vida 44) y no roba nada; no es un error y el turno sigue.

## Descarte forzado

### CA-131 El rival descarta al comienzo de su turno

- Cubre: RF-26, D-05 (D3)
- Dado S4, y Ana jugó Spark
- Cuando Ana sigue jugando su turno 15
- Entonces Bruno no descarta nada durante el turno de Ana: ve que tiene 1 descarte pendiente. Al comenzar su turno 16, Bruno elige qué carta descartar de su mano. **Propuesta P-04** para el momento exacto (CA-807).

### CA-132 Dos descartes en el mismo turno

- Cubre: CL-05, RF-26
- Dado S4, y Ana jugó Spark y Elven Curse (2 descartes pendientes para Bruno)
- Cuando empieza el turno 16 de Bruno
- Entonces Bruno elige 2 cartas de su mano de 5 (Gold, Gold, Ruby, Influence, Orc Grunt); si elige los dos Gold, le quedan Ruby, Influence y Orc Grunt en la mano y su descarte pasa de 7 a 9.

### CA-133 Descarte con la mano vacía

- Cubre: CL-04, RF-26
- Dado S4-V (Bruno empieza el turno 16 con la mano vacía y 2 descartes pendientes)
- Cuando empieza el turno 16
- Entonces no pasa nada: los descartes pendientes se anulan y Bruno sigue con su turno.

## Turnos estrictos y jugar toda la mano

### CA-134 Solo actúa el jugador activo

- Cubre: H-1, CL-11, RF-26
- Dado S1, durante el turno 9 de Ana
- Cuando Bruno mira sus jugadas disponibles
- Entonces no tiene ninguna jugada del juego: no puede jugar cartas, usar habilidades, comprar, atacar, deshacer ni terminar el turno, y ningún efecto le pide elegir durante el turno de Ana (el descarte forzado espera a su turno: CA-131). Si envía una jugada, el servidor la rechaza (CA-023). **Propuesta P-18:** rendirse sigue disponible (CA-022).

### CA-135 No se puede terminar el turno con cartas en la mano

- Cubre: H-2, RF-24
- Dado S1, y Ana jugó Gold, Ruby y Profit (reserva 5 G y 4 C); le quedan Tithe Priest y Fire Gem en la mano
- Cuando intenta terminar el turno
- Entonces el botón de terminar turno no está disponible y, si envía la jugada, el servidor la rechaza y el estado no cambia. Cuando juega Tithe Priest y Fire Gem (reserva 7 G y 4 C), terminar turno vuelve a estar disponible, con los avisos de CA-125. **Propuesta P-17:** el tiempo agotado no es terminar el turno; ahí las cartas de la mano van al descarte (CA-010).

### CA-136 Las cartas robadas durante el turno también se juegan

- Cubre: H-2, H-3
- Dado S7
- Cuando Ana juega Fire Gem (2 G), Gold (3 G), Command (5 G, 3 C, vida 40 → 44, roba Ruby), Shortsword (5 C) y Gold (6 G)
- Entonces le queda Ruby en la mano y no puede terminar el turno. Cuando juega Ruby, la reserva es 8 G y 5 C, la mano queda vacía y terminar turno está disponible.

### CA-137 Botón "Jugar todas"

- Cubre: H-2, H-5
- Dado S0, turno 1 de Ana, con la mano Gold, Gold, Ruby (ninguna con la marca "orden importa")
- Cuando Ana pulsa "Jugar todas"
- Entonces se juegan Gold, Gold y Ruby en ese orden, el de la mano: reserva 4 G y mano vacía. El registro muestra las tres jugadas por separado, en ese orden, y Ana puede deshacerlas de a una (RF-28).

### CA-138 "Jugar todas" deshabilitado por una carta con la marca

- Cubre: H-5
- Dado S1 (mano Gold, Ruby, Profit, Tithe Priest, Fire Gem). Fire Gem lleva la marca "orden importa" por tener sacrificio (decisión del humano); las otras cuatro no (`../cartas-orden-importa.md`)
- Cuando Ana mira su mano
- Entonces el botón "Jugar todas" está deshabilitado y Fire Gem aparece resaltada; las otras cuatro no. Ana no ve la marca en ningún lado, solo el resaltado. Puede jugar a mano cualquiera de las cinco, en el orden que quiera. Si juega primero Gold, el botón sigue deshabilitado, porque Fire Gem sigue en la mano.

### CA-139 "Jugar todas" se rehabilita

- Cubre: H-5, H-2, H-4, H-7
- Dado CA-138
- Cuando Ana juega Fire Gem a mano (2 G) y después pulsa "Jugar todas", que ya está habilitado
- Entonces se juegan Gold (3 G), Ruby (5 G), Profit (7 G; su aliado da 4 C con Street Thug) y Tithe Priest (entra preparado), en ese orden. Reserva: 7 G y 4 C. El botón no usa los gastos de Street Thug ni de Tithe Priest ni el sacrificio de Fire Gem: los tres siguen disponibles.

### CA-140 "Jugar todas" con elecciones de una sola opción

- Cubre: H-2, H-3, RF-23, D-05 (D7)
- Dado S4 (mano Spark, Elven Curse, Gold, Gold, Gold; ninguna con la marca)
- Cuando Ana pulsa "Jugar todas"
- Entonces se juega Spark (3 C; el rival elegido es Bruno, solo), Elven Curse (6 C; Bruno, solo; se aplican los aliados de Spark, 2 C, y de Elven Curse, 3 C) y los tres Gold, sin que el botón se detenga. Reserva: 3 G y 14 C, como en CA-114. Bruno queda con 2 descartes pendientes. Si una elección tuviera más de una opción, el botón espera a que Ana elija (**Propuesta P-16**, CA-814).

## Acciones accionables (gasto y sacrificio)

### CA-141 El gasto es opcional y se usa en cualquier momento del turno

- Cubre: H-4, DR-11, RF-20
- Dado S1, y Ana jugó toda su mano (7 G y 4 C) sin usar ningún gasto
- Cuando compra Rayla (4 G; quedan 3 G y Orc Grunt pasa a la posición 5), ataca a Bruno con 4 C (41 → 37) y después usa el gasto de Tithe Priest eligiendo +1 V por cada campeón suyo en juego y el de Street Thug eligiendo +2 C
- Entonces Tithe Priest le da 2 V (Street Thug y Tithe Priest; Rayla está en el descarte y no cuenta): vida 38 → 40. Street Thug le da 2 C, que puede usar para atacar a Bruno (37 → 35). Ningún gasto se aplicó solo al jugar las cartas, y los dos se pudieron usar después de comprar y de atacar.

### CA-142 Terminar el turno con una acción accionable sin usar

- Cubre: H-4, RF-24, DR-13, DR-20
- Dado S1, y Ana jugó toda su mano (7 G y 4 C), usó el gasto de Street Thug (+2 C: 6 C) y el de Tithe Priest (+2 V: vida 40), compró Rayla (4) y Bribe (3) y atacó a Bruno con 6 C (41 → 35), sin sacrificar Fire Gem
- Cuando pulsa terminar turno
- Entonces el juego le avisa solo de que le queda el sacrificio de Fire Gem sin usar (0 G, 0 C y nada comprable) y le pide confirmación. Si confirma, el turno termina: Fire Gem va al descarte como cualquier objeto (DR-20) sin dar sus 3 C, la pila de gemas sigue en 12 y el descarte de Ana queda con 12 cartas (6 + Rayla + Bribe + Gold, Ruby, Profit y Fire Gem).

## Mano entre turnos

### CA-143 La mano siguiente se ve durante el turno del rival

- Cubre: H-6, RF-25, DR-40, DR-41
- Dado S0, al terminar el turno 1 de Ana (CA-128: roba Gold, Dagger, Gold, Gold y Shortsword)
- Cuando se juega el turno 2 de Bruno
- Entonces Ana ve en su mano esas 5 cartas durante todo el turno de Bruno, pero no puede jugarlas (H-1). Bruno solo ve que Ana tiene 5 cartas en la mano y 2 en el mazo. Al comenzar el turno 3, Ana juega con esa misma mano (3 G y 3 C, como en S0).
