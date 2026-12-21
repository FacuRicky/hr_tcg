# Criterios: preparación, turno y habilidades

Estado: v1 (T-005). Datos: `00-datos-de-ejemplo.md`. Los criterios marcados **Propuesta** dependen de una decisión pendiente del humano (ver `huecos-de-reglas.md`).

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

- Cubre: DR-10
- Dado S1
- Cuando Ana juega Ruby
- Entonces no paga nada, gana 2 G al momento y Ruby queda en su zona de juego hasta el final del turno.

### CA-108 El campeón entra preparado y se queda

- Cubre: DR-10, DR-11
- Dado S1
- Cuando Ana juega Tithe Priest
- Entonces Tithe Priest entra preparado, su gasto se puede usar en ese mismo turno y, al terminar el turno, Tithe Priest sigue en juego (no va al descarte).

### CA-109 El gasto se usa una vez y gasta al campeón

- Cubre: DR-11, RF-23
- Dado S1
- Cuando Ana activa el gasto de Street Thug y elige +2 C
- Entonces la reserva gana 2 C, Street Thug queda gastado y su gasto ya no se ofrece como jugada en este turno.

### CA-110 Preparar permite usar el gasto otra vez

- Cubre: DR-11
- Dado S5-RT, y Ana usó el gasto de Tithe Priest eligiendo +1 G (Tithe Priest gastado)
- Cuando juega Rally the Troops (su aliado se cumple con Tithe Priest, que es Imperial)
- Entonces gana 5 C y 5 V (su vida pasa de 47 a 50, no a 52, por el tope de DR-02), el aliado prepara a Tithe Priest (único campeón propio: se elige solo) y Ana puede volver a usar su gasto.

### CA-111 Preparar un campeón que no usó su gasto

- Cubre: CL-10, DR-11
- Dado S5-RT, y Ana todavía no usó el gasto de Tithe Priest
- Cuando juega Rally the Troops
- Entonces Tithe Priest sigue preparado, el efecto de preparar no tiene consecuencia y Ana puede usar el gasto una sola vez.

## Habilidades de aliado

### CA-112 Aliado automático

- Cubre: RF-22, DR-12
- Dado S1 (Street Thug, del Guild, está en juego)
- Cuando Ana juega Profit
- Entonces gana 2 G y, sin pulsar nada más, gana 4 C del aliado de Profit.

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

- Cubre: RF-22, DR-13, D-24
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

- Cubre: RF-24, D-05 (D9)
- Dado S1, y Ana jugó Gold, Ruby, Profit y Tithe Priest (reserva 5 G y 4 C) sin usar ningún gasto
- Cuando pulsa terminar turno
- Entonces el juego le avisa de que le quedan los gastos de Street Thug y Tithe Priest sin usar, 4 C sin gastar y cartas que puede comprar, y le pide confirmación. Si cancela, sigue en su turno sin cambios; si confirma, el turno termina.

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
