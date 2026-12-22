# Reglamento del juego

Alcance: este documento explica las reglas de nuestro clon de Hero Realms (partida 1 contra 1 del MVP) para alguien que nunca jugó. Tarea T-036, dueño: agente Negocio.

Fuentes: `docs/negocio/hero-realms-referencia.md` (secciones 2 a 8, juego físico), `docs/02-diseno-solucion.md` (sección 3, reglas del proyecto) y `docs/negocio/nombres-de-cartas.md` (nombres en español).

Si este reglamento contradice la sección 3 de `docs/02-diseno-solucion.md`, manda esa sección y se corrige este documento.

## 1. Objetivo y cómo se gana

Dos jugadores se enfrentan. Cada uno empieza con un mazo pequeño de cartas y 50 de vida. Durante la partida compran cartas mejores en un mercado común, las suman a su mazo y atacan al rival.

Un jugador pierde en el momento en que su vida llega a 0 o menos, aunque sea a mitad de un turno. El turno no sigue y lo que quedaba por resolver no se resuelve.

La partida también puede terminar de otras formas:

- **Rendición:** un jugador puede rendirse en cualquier momento, también durante el turno del rival. Pierde.
- **Abandono:** en una partida con tiempo, si un jugador se desconecta y no vuelve, el que sigue conectado gana.
- **Límite de 48 horas:** en una partida libre (sin tiempo por turno), al cumplirse 48 horas desde la creación gana el que tiene más vida. Con la misma vida es empate.

## 2. Qué tiene cada jugador al empezar

Cada jugador tiene su propio **mazo inicial** de 10 cartas, todas de coste 0:

| Carta | Copias | Qué hace |
|---|---|---|
| Oro | 7 | +1 de oro |
| Rubí | 1 | +2 de oro |
| Daga | 1 | +1 de combate |
| Espada corta | 1 | +2 de combate |

Además:

- Los dos empiezan con **50 de vida**.
- Se baraja el mazo de mercado (80 cartas de las cuatro facciones) y se ponen boca arriba sus 5 primeras cartas: es la **fila de mercado**.
- Al lado queda la pila de 16 **gemas de fuego**, siempre a la vista.
- Hay una **pila de sacrificio** común, adonde van las cartas que salen del juego.
- Cada jugador baraja su mazo.
- El juego sortea quién empieza. El primero roba **3 cartas** y el segundo **5**, para compensar la ventaja de empezar.

Cada jugador tiene cuatro zonas propias: mazo (boca abajo), mano, cartas en juego y descarte (boca arriba).

## 3. El turno paso a paso

Solo actúa el jugador activo. El rival no puede jugar ni interrumpir; si un efecto le pide elegir algo, lo elige al comienzo de su propio turno.

Los turnos se cuentan para toda la partida: el primer turno del primer jugador es el turno 1, el primero del segundo jugador es el turno 2, y así.

### 3.1 Comienzo del turno

En este orden:

1. Sube el contador de turnos. Si el mercado se agotó en el turno anterior, el multiplicador de daño pasa de x2 a x3 (sección 7.4).
2. **Fatiga:** desde el turno 40 de la partida, el jugador activo recibe 1 de daño al empezar cada turno. Siempre es 1, no aumenta, pero el multiplicador de daño lo afecta.
3. Si la fatiga dejó al jugador en 0 de vida o menos, pierde y la partida termina.
4. **Descartes pendientes:** si en el turno anterior el rival le jugó una carta que obliga a descartar, ahora elige qué cartas descartar, viendo su mano completa y antes de hacer cualquier otra cosa. Si no tiene cartas en la mano, no pasa nada.
5. Empieza la fase principal.

En una partida con tiempo, el reloj del turno corre desde el paso 4.

### 3.2 Fase principal

El jugador puede hacer estas cosas en el orden que quiera y tantas veces como pueda:

- Jugar una carta de la mano. Jugar no cuesta nada.
- Usar el gasto de un campeón o el autosacrificio de una carta en juego (sección 5).
- Comprar cartas del mercado o gemas de fuego con oro (sección 7).
- Atacar con combate al rival o a sus campeones, solo si ya no tiene cartas en la mano (sección 6).

Hay dos límites:

- **Hay que jugar toda la mano.** No se puede terminar el turno con cartas en la mano.
- **Elección pendiente.** Cuando un efecto pide elegir, el jugador solo puede elegir o rendirse. No puede hacer nada más hasta resolverla.

Para terminar el turno hay un botón, disponible con la mano vacía. Si quedan gastos de campeón sin usar, combate sin gastar o alguna carta que se puede comprar, el juego avisa y pide confirmar. El aviso nunca menciona los autosacrificios.

### 3.3 Fase de descarte

Al terminar el turno:

1. Se pierden el oro y el combate que sobraron.
2. Las acciones y los objetos en juego van al descarte.
3. Los campeones propios se **preparan** (vuelven a estar disponibles) y se quedan en juego.
4. El daño que recibieron los campeones este turno se borra.

### 3.4 Fase de robo

El jugador roba 5 cartas para su próximo turno. Las ve durante el turno del rival; el rival solo ve cuántas tiene.

Si hay que robar o revelar y el mazo está vacío, se baraja el descarte y forma un mazo nuevo. Esto vale para cualquier robo del turno, no solo esta fase. Las cartas que están en juego no entran en el mazo nuevo. Si el mazo y el descarte están vacíos, se roban las que haya, sin error.

Después el turno pasa al rival.

### 3.5 Tiempo agotado

En una partida con tiempo, si el jugador agota el reloj pierde el turno. Se aplican el descarte y el robo como si hubiera terminado: las cartas de la mano van al descarte sin jugarse, los descartes que le tocaban al rival se anulan, y una elección pendiente se descarta sin efecto (lo que se pagó para activarla no se devuelve). El turno perdido cuenta como turno para la fatiga y para el multiplicador.

## 4. Recursos

- **Oro:** sirve para comprar. Se acumula en una reserva durante el turno y se pierde al terminarlo.
- **Combate:** sirve para atacar. También se acumula y se pierde al terminar el turno.
- **Vida:** es la puntuación. La vida ganada se suma al momento, pero **nunca supera la vida inicial** (50). Con 47 de vida, ganar 5 deja al jugador en 50.

El jugador ve siempre su oro y su combate en contadores que el juego calcula solo.

**Qué se ve y qué no.** Cada jugador ve su mano, las dos vidas, las cartas en juego de los dos, la fila de mercado, cuántas cartas tiene cada mazo y cada mano, y los descartes y la pila de sacrificio. Nadie ve la mano del rival, el orden de ningún mazo ni la semilla del azar.

## 5. Cartas y habilidades

### 5.1 Tipos de carta

| Tipo | Al jugarla | Al final del turno |
|---|---|---|
| Acción | Su efecto se aplica al momento | Va al descarte |
| Objeto | Su efecto se aplica al momento | Va al descarte |
| Campeón | Entra **preparado** y se queda en juego | Se queda en juego hasta que lo aturden o se sacrifica |

Cada carta del mercado tiene un coste y, si es de facción, pertenece a una de cuatro: **Imperio** (vida y campeones), **Gremio** (oro, aturdir y compras), **Necros** (sacrificar cartas y combate) o **Salvajes** (combate, robo y descarte del rival). Los campeones tienen además una defensa, y algunos son **guardias**.

### 5.2 Habilidades

- **Efecto principal:** lo que dice la carta arriba (oro, combate, vida, robar...). Se aplica solo al jugarla.
- **Gasto:** habilidad de un campeón preparado. Es una acción manual: el jugador decide si la usa y cuándo, dentro de su fase principal. Al usarla el campeón queda gastado. Se puede usar el mismo turno en que el campeón entra. Si otro efecto lo prepara, se puede volver a usar. Un efecto que gasta a un campeón, o que lo hace entrar gastado, no activa su gasto.
- **Aliado:** se aplica solo, sin que el jugador haga nada, en cuanto tiene en juego **otra** carta de la misma facción. Cuentan también los campeones gastados. Se aplica una vez por turno por carta, y no importa el orden en que se jugaron.
- **Sacrificio:** la carta va a la pila de sacrificio y sale de la partida. Una gema de fuego sacrificada vuelve a su pila en lugar de ir a la de sacrificio.
  - **Autosacrificio:** sacrificar la propia carta para usar su habilidad de sacrificio (Gema de fuego, Influencia, Palabra de poder, Bomba de fuego, Abundancia, Forma de lobo). Es manual y opcional, y se puede hacer también al final del turno.
  - **Sacrificar otra carta:** algunas cartas permiten sacrificar otra carta de la mano o del descarte (Toque mortal, La podredumbre, Recompensa oscura, Drenar vida, Lys la Invisible, Krythos señor vampiro, Tyrannor el Devorador). Así se adelgaza el mazo. La carta sacrificada de esta forma no activa su propia habilidad de sacrificio.

Ninguna acción manual (gasto o autosacrificio) se aplica sola, aunque no pida elegir nada.

### 5.3 Orden de resolución

Los efectos se resuelven en el orden del texto, de arriba abajo, cada uno completo antes del siguiente. Al jugar una carta se aplican primero sus efectos de arriba y después los aliados que se habilitan por su entrada.

Si un efecto pide elegir (un objetivo, una opción "o", un efecto "puedes"), se pregunta al llegar a ese efecto. El jugador ve solo las opciones válidas. Si hay una sola opción obligatoria, se elige sola. Un efecto "puedes" se puede rechazar.

Si un efecto no tiene objetivo válido, se aplica la parte que se pueda. Por ejemplo, "aturde a un campeón y roba una carta" sin campeones rivales solo roba.

Algunas cartas cuentan cartas propias en juego (por ejemplo Leva: +1 de vida por cada campeón propio). Esas cuentas se recalculan cada vez que entra en juego una carta de las que cuentan, aunque el efecto ya se haya aplicado, y la diferencia se suma. Así el orden en que se juegan las cartas no cambia el resultado.

### 5.4 Un solo modificador de compra

Algunas cartas cambian adónde va la próxima compra (Soborno y Rasmus el Contrabandista: encima del mazo; Engaño: a la mano). Si hay varios activos, vale solo el último. El modificador dura hasta el final del turno y se consume en la primera compra a la que se aplica. Si no se aplica a la carta comprada (Soborno solo vale para acciones, y una gema de fuego no es una acción), la carta va al descarte y el modificador sigue activo para la próxima compra.

### 5.5 Botón "Jugar todas"

En lugar de jugar las cartas de a una, el jugador puede pulsar **Jugar todas**, que las juega en el orden de la mano. Si un efecto pide elegir entre varias opciones, el botón espera la elección y sigue. Una carta robada mientras tanto se agrega al final de la mano y también se juega.

Hay 7 cartas en las que el orden importa, porque sacrifican otra carta de la mano o del descarte (las de la lista del apartado 5.2). Si hay una de ellas en la mano, el botón no juega nada, lo dice y la resalta. Si una entra en la mano mientras el botón juega, el botón se detiene ahí y la resalta. El jugador no ve una marca en la carta: ve ese resultado.

## 6. Combate

### 6.1 Atacar

El combate acumulado se reparte como el jugador quiera entre el rival y sus campeones, en tantos ataques como quiera. Atacar al rival le baja la vida. El combate que da un campeón va a la reserva común: los campeones no pelean entre sí.

**No se ataca con cartas en la mano.** Mientras quede alguna carta en la mano, no se puede atacar. Sí se puede comprar. Una carta comprada que va a la mano (con Engaño) también bloquea el ataque hasta jugarla.

Un jugador no puede atacarse a sí mismo ni a sus campeones, ni aturdir a sus propios campeones.

### 6.2 Aturdir

La **defensa** de un campeón es el daño que hay que hacerle en un mismo turno para **aturdirlo**. Un campeón aturdido va al descarte de su dueño: no sale de la partida y su dueño lo volverá a robar. Si el daño no llega a la defensa, el campeón sigue en juego y el daño se borra al final del turno.

Algunas cartas dicen "aturde a un campeón objetivo": aturden sin gastar combate y respetan a los guardias. No cuentan como ataque, así que se resuelven aunque queden cartas en la mano.

### 6.3 Guardias

Mientras un jugador tenga un **guardia preparado**:

- no se lo puede atacar;
- sus campeones que no son guardias no se pueden atacar ni elegir como objetivo.

Los guardias no protegen a otros guardias, y un guardia gastado no protege. Los efectos sin objetivo ("todos los campeones", "el campeón con más defensa") y el daño directo ignoran a los guardias.

### 6.4 Ejemplo de combate

El rival tiene 30 de vida y en juego a Hombre de armas (guardia, defensa 4) y a Sacerdote del diezmo (defensa 3). El jugador activo tiene 9 de combate y la mano vacía.

1. No puede atacar al rival ni al Sacerdote: los protege el guardia.
2. Gasta 4 contra Hombre de armas. Lo aturde y va al descarte del rival. Quedan 5.
3. Ya no hay guardia. Gasta 3 contra el Sacerdote y lo aturde. Quedan 2.
4. Gasta 2 contra el rival, que baja a 28.

Con el multiplicador en x2 (sección 7.4), le bastan 2 de combate para el guardia (2 × 2 = 4) y 2 para el Sacerdote (4, más que su defensa de 3). Los 5 que quedan hacen 10 de daño y el rival baja a 20.

## 7. Mercado

### 7.1 Comprar

Comprar resta el coste de la reserva de oro y pone la carta en el **descarte** del comprador, salvo que un efecto diga otra cosa. Comprar no es jugar: la carta comprada no aplica sus habilidades ese turno.

El hueco que deja la compra en la fila se rellena al momento con la siguiente carta del mazo de mercado.

### 7.2 Gemas de fuego

Las gemas de fuego cuestan 2 y se pueden comprar siempre que quede alguna en su pila. Dan +2 de oro al jugarlas y, si se sacrifican, +3 de combate; al sacrificarse vuelven a la pila. Si se acaban las 16, no se pueden comprar hasta que vuelva alguna.

### 7.3 Ejemplo de mercado

El jugador tiene 5 de oro. En la fila está Matón callejero (coste 3).

1. Compra Matón callejero: le quedan 2 de oro. El Matón va a su descarte y el hueco de la fila se rellena con la siguiente carta del mazo de mercado.
2. Compra una gema de fuego por 2: le queda 0. La gema va a su descarte.
3. Si se arrepiente, puede deshacer la compra de la gema y recuperar los 2 de oro. No puede deshacer la del Matón, porque cambió la fila (sección 8).

### 7.4 Mercado agotado y multiplicador de daño

El mercado se agota en el momento en que la última carta del mazo de mercado pasa a la fila. Desde entonces:

- Los huecos que se abran en la fila quedan vacíos. El mazo de mercado no se rehace con la pila de sacrificio.
- Todo el daño se multiplica: **x2** hasta el final de ese turno y **x3** desde el comienzo del turno siguiente hasta el final de la partida.

El multiplicador se aplica al hacer daño, a cada punto: 2 de combate contra un campeón con x3 le hacen 6 de daño. Vale para el combate contra jugadores y campeones y para el daño directo, incluida la fatiga. No afecta al oro, a la vida ganada ni al combate que está en la reserva. El daño hecho antes de que cambie el multiplicador no se recalcula.

## 8. Deshacer

Durante su turno, el jugador puede deshacer su última acción, y repetir para deshacer varias, hasta el último **punto sin retorno**. Deshacer devuelve todo exactamente a como estaba: oro, combate, vida y daño de los campeones. En una partida con tiempo, no devuelve el tiempo gastado.

**Se puede deshacer:**

- Jugar una carta (también las que jugó "Jugar todas", de a una).
- Usar un gasto.
- Un ataque, aunque haya aturdido a un campeón: vuelve a la mesa con el daño que tenía.
- Cualquier sacrificio, de la propia carta o de otra de la mano o del descarte.
- Comprar una gema de fuego.

**No se puede deshacer, y bloquea todo lo anterior (punto sin retorno):**

- Comprar una carta de la fila, aunque el mazo de mercado esté vacío.
- Robar o revelar una carta del mazo.
- Barajar el descarte para formar un mazo nuevo.
- Cualquier efecto que use el azar.
- Terminar el turno y terminar la partida (por ejemplo, un ataque que deja al rival en 0).

Solo se deshacen acciones propias del turno en curso, nunca las del rival ni las de turnos anteriores.

## 9. Diferencias con el Hero Realms físico

- Solo 1 contra 1, con el mazo inicial genérico y 50 de vida. Sin clases de personaje.
- **Tope de vida:** la vida no supera la inicial. En el físico no hay tope.
- **Fatiga:** 1 de daño por turno desde el turno 40 de la partida. No existe en el físico.
- **Mercado agotado:** huecos vacíos y multiplicador de daño x2 y después x3. El físico no tiene una regla para esto en partida competitiva.
- **Descarte forzado en el turno propio:** el afectado descarta al comienzo de su turno, viendo su mano. En el físico descarta en el turno del rival.
- **Turnos estrictos:** el rival nunca actúa durante el turno ajeno, salvo rendirse.
- **Aliados automáticos**, y gasto y autosacrificio como acciones manuales. En el físico el jugador activa todo a mano.
- **Hay que jugar toda la mano** antes de terminar el turno, con el botón "Jugar todas" y su detención ante las cartas en las que el orden importa.
- **No se ataca con cartas en la mano.**
- **Recálculo de cuentas** de los efectos que cuentan cartas en juego.
- **Un solo modificador de compra** activo: vale el último.
- **No se aturden campeones propios.**
- **Opción única automática:** si solo hay una opción obligatoria, se elige sola.
- **Avisos al terminar el turno** por gastos, combate o compras pendientes.
- **Deshacer** hasta el último punto sin retorno.
- **Tipos de partida:** con tiempo por turno (40 segundos, 1 minuto o 3 minutos) o libre, con un máximo de 48 horas.
- Todo en español; la carta Gold se llama Oro.

## 10. Trazabilidad

| Sección del reglamento | Reglas del diseño |
|---|---|
| 1. Objetivo y cómo se gana | DR-03 (y RF-05, RF-06, RF-09, RF-30) |
| 2. Qué tiene cada jugador | RF-10 a RF-12 (sin DR propia) |
| 3. Turno: comienzo | DR-04, DR-05, DR-07, DR-08 |
| 3. Turno: fase principal | DR-08, DR-18, DR-36 (y RF-24, RF-24b) |
| 3. Turno: descarte y robo | DR-01, DR-20, DR-21, DR-31 |
| 3. Turno: tiempo agotado | DR-07 (y RF-08) |
| 4. Recursos | DR-01, DR-02, DR-40, DR-41 |
| 5. Cartas y habilidades | DR-10 a DR-15, DR-17, DR-19 |
| 5. Modificador de compra | DR-16 |
| 5. Jugar todas | DR-17 (y RF-24b, RF-24c) |
| 6. Combate | DR-30 a DR-36, DR-06 |
| 7. Mercado | DR-05, DR-06, DR-13, DR-22 a DR-24 |
| 8. Deshacer | DR-50 a DR-53 |
| 9. Diferencias con el físico | DR-02, DR-04, DR-05, DR-07, DR-08, DR-12, DR-16, DR-19, DR-35, DR-36, DR-50 |

Todas las DR de la sección 3 del diseño (DR-01 a DR-24, DR-30 a DR-36, DR-40, DR-41, DR-50 a DR-53) tienen al menos una sección.

## 11. Huecos y contradicciones para el humano

No se inventó ninguna regla. Estos puntos salen de comparar los documentos leídos:

1. **Referencia desactualizada sobre el descarte forzado.** `hero-realms-referencia.md` (final de la sección 9.5) dice que el momento del descarte forzado está "pendiente de que lo confirme el humano". El diseño ya lo cerró (comienzo del turno, paso 4). Hay que actualizar la referencia.
2. **Poner una carta encima del mazo, ¿es punto sin retorno?** Los puntos sin retorno incluyen "modificar el mazo de un jugador", pero la lista explícita no nombra a Atraco (pone una carta del descarte encima del mazo) ni al gasto de Varrick (pone un campeón del descarte encima del mazo). Por la regla general lo serían; falta confirmarlo.
3. **Gema de fuego comprada con un modificador de compra.** Comprar una gema "no modifica ningún mazo y se puede deshacer". Pero con Rasmus activo la gema va encima del mazo, y con Engaño va a la mano. Falta decidir si en esos casos la compra de la gema se sigue pudiendo deshacer.
4. **Daño directo sin cartas que lo usen.** El diseño habla de daño directo que ignora guardias y se multiplica, pero en el set base solo la fatiga hace daño directo. No es una contradicción; queda anotado para cartas futuras.
5. **Frase de la regla del tope de vida.** El diseño dice que "en el turno propio la vida solo sube", pero la fatiga baja la vida al comienzo del turno propio. El resultado no cambia (el tope solo actúa al ganar vida), pero conviene corregir la frase para que no confunda.
