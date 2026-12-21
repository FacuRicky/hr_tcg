# Criterios: partida en línea, tiempo, desconexión y vistas

Estado: v1 (T-005). Datos: `00-datos-de-ejemplo.md`. Los criterios marcados **Propuesta** dependen de una decisión pendiente del humano (ver `huecos-de-reglas.md`).

Los nombres exactos de botones, argumentos y mensajes de error los fijan el contrato (T-007) y el cliente. Los criterios piden el comportamiento, no el texto literal.

## Crear y unirse

### CA-001 Crear una partida con tiempo

- Cubre: RF-01, RF-07
- Dado que Ana abrió el juego y tiene su nombre guardado
- Cuando crea una partida, elige "con tiempo" y el límite de 1 minuto
- Entonces el juego le muestra un código de invitación con un botón para copiarlo, y la partida queda esperando al segundo jugador con tipo "con tiempo, 1 minuto".

### CA-002 Opciones de tipo de partida

- Cubre: RF-07
- Dado que Ana está creando una partida
- Cuando abre la elección de tipo
- Entonces puede elegir exactamente: con tiempo de 40 segundos, con tiempo de 1 minuto, con tiempo de 3 minutos, o libre (sin límite por turno, 48 horas como máximo). No hay otras opciones.

### CA-003 Unirse con un código válido

- Cubre: RF-02, RF-03
- Dado que Ana creó la partida de CA-001 y le pasó el código a Bruno
- Cuando Bruno pega el código y confirma
- Entonces Bruno entra en la partida, Ana ve el nombre "Bruno" y Bruno ve el nombre "Ana", y la partida empieza sola, sin que nadie pulse otro botón, con la preparación de S0.

### CA-004 Código inventado

- Cubre: RF-02, CL-12, RNF-03
- Dado que Ana creó una partida
- Cuando Bruno pega un código que no generó ningún servidor (por ejemplo, el de CA-001 con un carácter cambiado)
- Entonces Bruno ve un mensaje de error claro de código inválido, no entra en la partida y el servidor cierra la conexión. La partida de Ana sigue esperando.

### CA-005 Código reutilizado

- Cubre: RF-02, CL-12, RNF-03
- Dado que Bruno ya entró en la partida de Ana con su código
- Cuando un tercer jugador, Carla, pega el mismo código
- Entonces Carla ve un mensaje de error de código ya usado y no entra. La partida de Ana y Bruno no cambia.

### CA-006 Ninguna jugada antes de unirse

- Cubre: RNF-03, CL-11
- Dado que Bruno se conectó al servidor de Ana pero todavía no envió el código
- Cuando envía una jugada (por ejemplo, terminar turno)
- Entonces el servidor la rechaza y no cambia el estado. Si el código no llega en el plazo fijado por el contrato, el servidor cierra la conexión.

### CA-007 Nombre del jugador la primera vez

- Cubre: RNF-08, RF-03
- Dado que Ana abre el juego por primera vez en su PC
- Cuando el juego arranca
- Entonces le pide su nombre antes de llegar al menú, y al escribir "Ana" lo guarda junto con un identificador único. La segunda vez que abre el juego no se lo vuelve a pedir y el rival ve "Ana" al empezar una partida.

### CA-008 Servidor sin pantalla

- Cubre: RF-04
- Dado un PC con el juego instalado
- Cuando se arranca en modo `--headless` como servidor, con tipo "con tiempo" y límite de 1 minuto como argumentos
- Entonces no abre ninguna ventana, muestra por consola dos códigos de invitación distintos, uno por jugador, y una partida con tiempo de 1 minuto empieza sola cuando Ana y Bruno se unen con un código cada uno. Ninguno de los dos códigos sirve una segunda vez.

## Tiempo por turno

### CA-009 Tiempo visible para los dos

- Cubre: RF-07
- Dado S1, partida con tiempo de 1 minuto, al comienzo del turno 9 de Ana
- Cuando pasan 15 segundos sin que Ana haga nada
- Entonces Ana y Bruno ven el tipo de partida y que a Ana le quedan 45 segundos.

### CA-010 Tiempo agotado

- Cubre: RF-08, RF-25
- Dado S1, y Ana jugó Gold y Ruby (reserva 3 G) y no hizo nada más
- Cuando se cumplen los 60 segundos del turno
- Entonces Ana pierde el turno: pierde los 3 G; Gold y Ruby y las tres cartas de su mano (Profit, Tithe Priest y Fire Gem) van al descarte, que pasa de 6 a 11 cartas; Street Thug sigue en juego y preparado; Ana roba Gold, Taxation, Gold y Dagger, el mazo queda vacío, baraja el descarte de 11 cartas y roba 1 más; empieza el turno 10 de Bruno. **Propuesta P-17:** aunque Ana no puede terminar el turno con cartas en la mano (H-2), el tiempo agotado no es terminar el turno y las cartas de la mano van al descarte.

### CA-011 Tiempo agotado con una elección pendiente

- Cubre: CL-17, RF-08
- Dado S1, y Ana activó el gasto de Street Thug, que le pide elegir entre +1 G y +2 C
- Cuando se cumplen los 60 segundos sin que elija
- Entonces la elección se descarta sin dar ni oro ni combate, se aplican la fase de descarte y la de robo como en CA-010 y empieza el turno de Bruno. **Propuesta P-06:** Street Thug queda gastado (activar el gasto ya lo gastó y no se devuelve) y la fase de descarte lo prepara, así que empieza el turno 11 de Ana preparado.

## Desconexión (partida con tiempo)

Línea de tiempo común: S1, partida con tiempo de 1 minuto. En el segundo 10 del turno 9 de Ana, Bruno pierde la conexión.

### CA-012 Aviso de desconexión

- Cubre: RF-05
- Dado S1 y Bruno pierde la conexión en el segundo 10 del turno de Ana
- Cuando el servidor detecta la desconexión
- Entonces Ana ve al momento un aviso de que Bruno está desconectado, y puede seguir jugando su turno con normalidad hasta terminarlo.

### CA-013 El desconectado pierde su turno y la partida se pausa

- Cubre: RF-05, RF-08, CL-13
- Dado CA-012, y Ana termina su turno en el segundo 30
- Cuando empieza el turno 10 de Bruno, que sigue desconectado, y pasan sus 60 segundos
- Entonces Bruno pierde el turno (fase de descarte y de robo como en RF-08), empieza el turno 11 de Ana y la partida se pausa: nadie puede jugar. Ana ve una cuenta atrás de 30 segundos con los botones Finalizar partida y Esperar.

### CA-014 Sin respuesta en la cuenta atrás

- Cubre: RF-05
- Dado CA-013, con la pausa empezada en el instante P
- Cuando pasan 30 segundos sin que Ana pulse ningún botón
- Entonces cuenta como Esperar: la partida sigue en pausa y el botón Finalizar partida sigue visible. Detalle de interfaz, no requisito: la cuenta atrás de 30 segundos deja de mostrarse.

### CA-015 Finalizar partida durante la pausa

- Cubre: RF-05, RF-30, D-16
- Dado CA-013 o CA-014
- Cuando Ana pulsa Finalizar partida en cualquier momento de la pausa
- Entonces la partida termina, Ana gana con motivo "abandono del rival" y los dos guardan el resultado (CA-410).

### CA-016 Fin a los 5 minutos de pausa

- Cubre: RF-05, RF-30, D-16
- Dado CA-014, con la pausa empezada en el instante P y Bruno sin volver
- Cuando llega el instante P + 5 minutos
- Entonces la partida termina sola y Ana gana con motivo "abandono del rival".

### CA-017 Reconexión durante la pausa

- Cubre: RF-05b, CL-18
- Dado CA-014, en el instante P + 2 minutos
- Cuando Bruno vuelve a conectarse a la partida
- Entonces Ana ve que Bruno volvió, la pausa termina y la partida sigue con el turno 11 de Ana. Bruno no recupera su turno 10. **Propuesta P-13:** el turno 11 de Ana empieza con sus 60 segundos completos al terminar la pausa.

### CA-018 Desconexión durante el turno del desconectado

- Cubre: RF-05
- Dado S1, y Ana termina el turno 9; en el segundo 20 del turno 10, Bruno pierde la conexión
- Cuando siguen pasando los segundos del turno 10
- Entonces el temporizador de Bruno sigue corriendo; en el segundo 60 Bruno pierde el turno y la partida se pausa como en CA-013.

### CA-019 El anfitrión cierra el juego

- Cubre: CL-14, D-25
- Dado S1 en una partida con tiempo, con Ana como anfitriona
- Cuando Ana cierra el juego
- Entonces la partida termina para los dos, Bruno ve un aviso de que la partida terminó porque el anfitrión se fue, y ninguno de los dos guarda un resultado.

### CA-020 El invitado cierra el juego

- Cubre: CL-14, RF-05
- Dado S1 en una partida con tiempo
- Cuando Bruno cierra el juego
- Entonces para Ana es una desconexión: se aplican CA-012 a CA-017.

## Rendición

### CA-021 Rendirse en el turno propio

- Cubre: RF-06, RF-30
- Dado S1, durante el turno de Ana
- Cuando Ana pulsa rendirse y lo confirma
- Entonces la partida termina, Bruno gana con motivo "rendición" y los dos ven el resultado.

### CA-022 Rendirse en el turno del rival

- Cubre: RF-06, H-1
- Dado S1, durante el turno de Ana
- Cuando Bruno pulsa rendirse y lo confirma
- Entonces la partida termina al momento, aunque no es su turno, y Ana gana con motivo "rendición". **Propuesta P-18:** con los turnos estrictos (H-1), rendirse no cuenta como jugada del juego y sigue permitido fuera del turno propio.

## Jugadas rechazadas

### CA-023 Jugada fuera de turno

- Cubre: CL-11, DR-53
- Dado S1, durante el turno de Ana
- Cuando Bruno envía una jugada de comprar Taxation
- Entonces el servidor la rechaza con un motivo de la lista cerrada del contrato (por ejemplo, "no es tu turno"), el estado no cambia (la fila sigue siendo FILA-A) y Ana no ve nada.

### CA-024 Jugada inválida

- Cubre: CL-11
- Dado S1, y Ana jugó Gold y Ruby (reserva 3 G)
- Cuando envía una jugada de comprar Rayla (coste 4)
- Entonces el servidor la rechaza con motivo "oro insuficiente" y el estado no cambia: Ana sigue con 3 G y Rayla sigue en la posición 5.

## Vistas e información oculta

### CA-025 Lo que ve cada jugador

- Cubre: DR-40, RF-21
- Dado S1
- Cuando Bruno mira la mesa durante el turno de Ana
- Entonces ve: la vida de Ana (38) y la suya (41); su propia mano; Street Thug en juego de Ana; la fila FILA-A; 60 cartas en el mazo de mercado; 12 gemas de fuego; la pila de sacrificio (Gold); que Ana tiene 5 cartas en la mano y 4 en el mazo; las 6 cartas del descarte de Ana; y la reserva de oro y combate de Ana a medida que juega.

### CA-026 Lo que nadie ve

- Cubre: DR-41
- Dado S1
- Cuando Bruno recibe su vista del servidor
- Entonces la vista no contiene qué cartas tiene Ana en la mano, el orden del mazo de Ana, el del mazo de Bruno, el del mazo de mercado ni la semilla. Solo las cantidades.

### CA-027 La vista de la anfitriona

- Cubre: DR-41
- Dado S1, con Ana como anfitriona y el servidor corriendo en su PC
- Cuando la interfaz de Ana recibe su vista
- Entonces la vista no contiene la mano de Bruno (Gold, Gold, Gold, Ruby, Dagger), el orden de ningún mazo ni la semilla, igual que la de Bruno en CA-026.

## Idioma

### CA-028 Todo en español

- Cubre: RNF-07, D-13
- Dado S1
- Cuando Ana mira la mesa, el registro y los avisos
- Entonces todos los textos están en español, incluidos los nombres y textos de las cartas (por ejemplo, Street Thug se muestra con su nombre en español de `../nombres-de-cartas.md`). Los nombres en inglés no aparecen en la interfaz.
