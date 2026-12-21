# Hero Realms: referencia de reglas y cartas (juego físico, set base)

Documento de conocimiento de dominio. Es la base del clon antes de aplicar cambios de equilibrio. Describe el juego **físico** de Wise Wizard Games (antes White Wizard Games), 2016, diseñado por Rob Dougherty y Darwin Kastle.

Las diferencias con el videojuego están en `hero-realms-digital-vs-fisico.md`.

Los textos de las cartas están parafraseados en español. Los nombres van en inglés, como en el juego, para poder buscarlos. Los nombres en español que usará el juego, aprobados por el humano, están en `nombres-de-cartas.md`.

## 1. Componentes del set base (144 cartas)

| Grupo | Cartas | Detalle |
|---|---|---|
| Mazo de mercado | 80 | 4 facciones × 20 cartas: 54 cartas distintas. Con las 5 básicas y las 8 caras de marcador, la caja tiene 67 cartas distintas. |
| Gemas de fuego (Fire Gem) | 16 | Pila aparte, boca arriba, siempre comprable |
| Mazos iniciales | 40 | 4 jugadores × 10 cartas |
| Marcadores de vida | 8 | 2 por jugador (decenas y unidades) |

Mazo inicial de cada jugador (10 cartas): 7 Gold, 1 Ruby, 1 Shortsword, 1 Dagger.

## 2. Recursos

- **Oro (Gold):** sirve para comprar cartas del mercado o gemas de fuego. Se acumula en una reserva durante la fase principal y se pierde al terminar el turno.
- **Combate (Combat):** sirve para atacar a rivales y a sus campeones. También se acumula en una reserva y se pierde al terminar el turno.
- **Vida (Health):** es la puntuación. Se empieza con 50. Con 0 o menos el jugador queda eliminado. La vida que se gana se suma al momento y no tiene tope. (En el proyecto sí hay tope: la vida inicial, por el cambio digital D1 y DR-02 del diseño.)

## 3. Preparación (2 jugadores)

1. Barajar el mazo de mercado y poner boca arriba sus 5 primeras cartas: esa es la **fila de mercado**.
2. Al lado, la pila de 16 gemas de fuego boca arriba.
3. Dejar espacio para la **pila de sacrificio**, que es compartida.
4. Cada jugador baraja su mazo personal.
5. Se sortea quién empieza. El primer jugador roba **3** cartas y el segundo **5**. Esto compensa la ventaja de empezar.

## 4. Turno

Tiene tres fases: **principal**, **descarte** y **robo**.

### 4.1 Fase principal

Las siguientes acciones se pueden hacer en cualquier orden y tantas veces como se pueda:

- Jugar una carta de la mano. Jugar una carta no cuesta nada.
- Usar habilidades de gasto, aliado o sacrificio de las cartas en juego.
- Comprar cartas del mercado o gemas de fuego con oro.
- Atacar con combate a un rival o a sus campeones.

No se puede actuar mientras se resuelve otro efecto, salvo que una carta lo indique.

### 4.2 Fase de descarte

1. Se pierde el oro sobrante.
2. Se pierde el combate sobrante.
3. Las acciones y los objetos en juego van a la pila de descarte.
4. Las cartas que queden en la mano van a la pila de descarte. No se guardan cartas para el turno siguiente.
5. Se **preparan** (enderezan) todos los campeones propios.

### 4.3 Fase de robo

- Se roban 5 cartas.
- Si el mazo se vacía al robar o revelar, se baraja la pila de descarte como mazo nuevo y se sigue robando. Esto vale en cualquier momento del turno.

**Por qué los campeones se preparan al final del turno propio** (aclaración oficial): así funcionan los efectos que gastan campeones rivales. Un guardia gastado no protege durante el resto de tu turno, y un campeón rival gastado no puede usar su habilidad de gasto en el turno siguiente de su dueño. Si se prepararan al inicio del turno, esos efectos no servirían.

## 5. Tipos de carta

| Tipo | Al jugarla | Al final del turno |
|---|---|---|
| Acción (Action) | La habilidad principal se resuelve al momento | Va al descarte |
| Objeto (Item) | La habilidad principal se resuelve al momento | Va al descarte |
| Campeón (Champion) | Entra **preparado** (vertical) y se queda en juego | Se queda en juego hasta que lo aturden o se sacrifica |

Las cartas también tienen **subtipos** (Spell, Curse, Assassin, Dragon, Human, etc.). No tienen efecto propio, pero algunas cartas los buscan.

Coste: está en la esquina superior derecha. Si no aparece, la carta cuesta 0.

## 6. Habilidades

| Habilidad | Símbolo | Cuándo | Límite |
|---|---|---|---|
| Principal | — | Al jugar una acción u objeto | Una vez |
| Gasto (Expend) | flecha girada | En cualquier momento de la fase principal, incluido el turno en que entra el campeón. Se gira la carta. | Una vez por turno, salvo que otro efecto la prepare |
| Aliado (Ally) | icono de facción | En cuanto haya **otra** carta de la misma facción en juego. El orden en que se jugaron no importa. | Una vez por turno cada una |
| Sacrificio (Sacrifice) | calavera o fuego | En la fase principal. La carta va a la pila de sacrificio. | Una vez, porque la carta sale del juego |

Detalles:

- Una carta sacrificada por otra causa (por ejemplo con Death Touch) no activa su habilidad de sacrificio.
- Una gema de fuego sacrificada vuelve a su pila en lugar de ir a la pila de sacrificio.
- "Gastar" o "entrar gastado" por un efecto no activa la habilidad de gasto. Solo gira la carta.
- Las cartas de un compañero **no** activan tus habilidades de aliado, incluso en modos por equipos.
- Los campeones en juego cuentan para las habilidades de aliado mientras sigan en la mesa, aunque estén gastados.

## 7. Combate, campeones y guardias

- **Defensa:** es el daño que hay que hacer a un campeón **en un mismo turno** para aturdirlo. El daño no se acumula entre turnos.
- **Aturdir (Stun):** el campeón va a la pila de descarte de su dueño. No sale de la partida y su dueño lo volverá a robar.
- **Atacar a un jugador:** se resta combate de la reserva y se baja la vida del rival. Se pueden repartir los ataques entre varios objetivos.
- El combate que da la habilidad de un campeón va a la reserva común. El campeón no pelea contra otros campeones.
- **"Aturdir al campeón objetivo"** aturde sin gastar combate.
- **Guardia (Guard):** mientras un jugador tenga un guardia **preparado**:
  - ese jugador no puede ser atacado;
  - sus campeones que no son guardias no pueden ser atacados ni elegidos como objetivo;
  - los guardias no protegen a otros guardias;
  - un guardia gastado no protege;
  - un guardia protege solo a su dueño, nunca a un compañero de equipo, salvo en el modo Hydra (sección 10).
- **Efectos sin objetivo** ("aturde a todos los campeones", "aturde al campeón con más defensa"): ignoran a los guardias.
- **Daño directo** ("inflige N de daño"): los guardias no lo evitan.
- **Efecto parcial:** si falta un objetivo, se resuelve la parte que se pueda. Por ejemplo, "aturde a un campeón y roba una carta" sin campeones en juego solo roba.
- No puedes atacarte a ti mismo, ni a tus campeones, ni a tus aliados.

## 8. Mercado y compras

- Comprar no es jugar: la carta va **a la pila de descarte**, no a la mano, salvo que un efecto diga otra cosa. Sus habilidades no se usan.
- El hueco que deja la carta comprada se rellena al momento con la siguiente del mazo de mercado. Mientras quede mazo de mercado, la fila tiene 5 cartas.
- Las gemas de fuego siempre se pueden comprar por 2, mientras quede alguna en su pila.
- **Mazo de mercado agotado, regla física:** las reglas del set base que se consultaron no dicen qué pasa en una partida competitiva; en una partida normal de 1 contra 1 es raro llegar a ese punto. **(?) Sin verificar.** Solo las campañas cooperativas tienen una regla propia: se barajan las cartas de mercado de la pila de sacrificio para formar un mazo nuevo, sin incluir gemas de fuego ni cartas iniciales. Esa regla no se usa en el proyecto.
- **Mazo de mercado agotado, decisión del proyecto** (DR-05, DR-23 y D-19 de `docs/02-diseno-solucion.md`): el mercado se agota cuando la última carta del mazo de mercado pasa a la fila. Los huecos que se abren después quedan vacíos, así que la fila puede tener menos de 5 cartas. El mazo de mercado no se rehace con la pila de sacrificio. Desde que se agota, el daño se multiplica por 2 hasta el final de ese turno y por 3 desde el turno siguiente hasta el final de la partida.
- Cualquier jugador puede mirar la pila de descarte de otro en cualquier momento.

## 9. Lista completa de cartas

Notación: **G** = oro, **C** = combate, **V** = vida. "Gasto:" es la habilidad de gasto, "Aliado:" la habilidad de aliado y "Sacrificio:" la de sacrificio. En "Def", **G** marca a un guardia.

> **Verificación de guardias.** La base de datos usada (ver Fuentes) no indica qué campeones son guardias. En los campeones de coste 4 o menos, el dato está verificado: cuadra con los totales del artículo oficial *Faction Breakdown*. En la facción Guild, el mismo artículo dice que hay exactamente 3 guardias, ninguno de coste 4 o menos. Los campeones marcados con **(?)** salen de mi memoria del juego y hay que confirmarlos con la carta física.

### 9.1 Cartas básicas (no están en el mercado)

| Carta | Copias | Tipo | Coste | Efecto |
|---|---|---|---|---|
| Gold | 28 (7 por jugador) | Objeto (moneda) | 0 | +1 G |
| Ruby | 4 (1 por jugador) | Objeto (gema) | 0 | +2 G |
| Dagger | 4 (1 por jugador) | Objeto (arma) | 0 | +1 C |
| Shortsword | 4 (1 por jugador) | Objeto (arma) | 0 | +2 C |
| Fire Gem | 16 | Objeto (gema) | 2 | +2 G. Sacrificio: +3 C |

### 9.2 Imperial (amarillo): vida, campeones y guardias baratos

| Carta | Copias | Tipo | Coste | Def | Efecto |
|---|---|---|---|---|---|
| Taxation | 3 | Acción | 1 | — | +2 G. Aliado: +6 V |
| Recruit | 3 | Acción | 2 | — | +2 G, +3 V y +1 V por cada campeón tuyo en juego. Aliado: +1 G |
| Close Ranks | 1 | Acción | 3 | — | +5 C y +2 C por cada campeón tuyo en juego. Aliado: +6 V |
| Rally the Troops | 1 | Acción | 4 | — | +5 C, +5 V. Aliado: prepara un campeón |
| Command | 1 | Acción | 5 | — | +2 G, +3 C, +4 V, roba 1 |
| Word of Power | 1 | Acción (Spell) | 6 | — | Roba 2. Aliado: +5 V. Sacrificio: +5 C |
| Domination | 1 | Acción | 7 | — | +6 C, +6 V, roba 1. Aliado: prepara un campeón |
| Tithe Priest | 2 | Campeón | 2 | 3 | Gasto: +1 G, o +1 V por cada campeón tuyo en juego |
| Man-at-Arms | 2 | Campeón | 3 | 4 G | Gasto: +2 C y +1 C por cada otro guardia tuyo en juego |
| Darian, War Mage | 1 | Campeón | 4 | 5 | Gasto: +3 C o +4 V |
| Master Weyan | 1 | Campeón | 4 | 4 G | Gasto: +3 C y +1 C por cada otro campeón tuyo en juego |
| Cristov, the Just | 1 | Campeón | 5 | 5 G (?) | Gasto: +2 C, +3 V. Aliado: roba 1 |
| Kraka, High Priest | 1 | Campeón | 6 | 6 (?) | Gasto: +2 V, roba 1. Aliado: +2 V por cada campeón tuyo en juego |
| Arkus, Imperial Dragon | 1 | Campeón | 8 | 6 G (?) | Gasto: +5 C, roba 1. Aliado: +6 V |

### 9.3 Guild (azul): oro, aturdir y manipular compras

| Carta | Copias | Tipo | Coste | Def | Efecto |
|---|---|---|---|---|---|
| Profit | 3 | Acción | 1 | — | +2 G. Aliado: +4 C |
| Intimidation | 2 | Acción (Rogue) | 2 | — | +5 C. Aliado: +2 G |
| Bribe | 3 | Acción | 3 | — | +3 G. Aliado: la próxima acción que compres este turno va encima de tu mazo |
| Death Threat | 1 | Acción (Assassin) | 3 | — | +1 C, roba 1. Aliado: aturde a un campeón objetivo |
| Hit Job | 1 | Acción (Assassin) | 4 | — | +7 C. Aliado: aturde a un campeón objetivo |
| Deception | 1 | Acción | 5 | — | +2 G, roba 1. Aliado: la próxima carta que compres este turno va a tu mano |
| Smash and Grab | 1 | Acción (Rogue) | 6 | — | +6 C. Puedes poner una carta de tu descarte encima de tu mazo |
| Fire Bomb | 1 | Acción | 8 | — | +8 C, aturde a un campeón objetivo, roba 1. Sacrificio: +5 C |
| Street Thug | 2 | Campeón | 3 | 4 | Gasto: +1 G o +2 C |
| Rasmus, the Smuggler | 1 | Campeón | 4 | 5 | Gasto: +2 G. Aliado: la próxima carta que compres este turno va encima de tu mazo |
| Myros, Guild Mage | 1 | Campeón | 5 | 3 G (?) | Gasto: +3 G. Aliado: +4 C |
| Parov, the Enforcer | 1 | Campeón | 5 | 5 G (?) | Gasto: +3 C. Aliado: roba 1 |
| Borg, Ogre Mercenary | 1 | Campeón | 6 | 6 G (?) | Gasto: +4 C |
| Rake, Master Assassin | 1 | Campeón | 7 | 7 | Gasto: +4 C. Puedes aturdir a un campeón objetivo |

### 9.4 Necros (rojo): adelgazar el mazo con sacrificios y combate

| Carta | Copias | Tipo | Coste | Def | Efecto |
|---|---|---|---|---|---|
| Death Touch | 3 | Acción (Curse) | 1 | — | +2 C. Puedes sacrificar una carta de tu mano o descarte. Aliado: +2 C |
| Influence | 3 | Acción | 2 | — | +3 G. Sacrificio: +3 C |
| The Rot | 2 | Acción (Curse) | 3 | — | +4 C. Puedes sacrificar una carta de tu mano o descarte. Aliado: +3 C |
| Dark Energy | 1 | Acción (Spell) | 4 | — | +7 C. Aliado: roba 1 |
| Dark Reward | 1 | Acción | 5 | — | +3 G. Puedes sacrificar una carta de tu mano o descarte. Aliado: +6 C |
| Life Drain | 1 | Acción (Curse) | 6 | — | +8 C. Puedes sacrificar una carta de tu mano o descarte. Aliado: roba 1 |
| Death Cultist | 2 | Campeón | 2 | 3 G | Gasto: +2 C |
| Cult Priest | 2 | Campeón | 3 | 4 | Gasto: +1 G o +1 C. Aliado: +4 C |
| Rayla, Endweaver | 1 | Campeón | 4 | 4 | Gasto: +3 C. Aliado: roba 1 |
| Varrick, the Necromancer | 1 | Campeón | 5 | 3 | Gasto: pon un campeón de tu descarte encima de tu mazo. Aliado: roba 1 |
| Lys, the Unseen | 1 | Campeón | 6 | 5 | Gasto: +2 C. Puedes sacrificar una carta de tu mano o descarte; si lo haces, +2 C más |
| Krythos, Master Vampire | 1 | Campeón | 7 | 6 | Gasto: +3 C. Puedes sacrificar una carta de tu mano o descarte; si lo haces, +3 C más |
| Tyrannor, the Devourer | 1 | Campeón | 8 | 6 G (?) | Gasto: +4 C. Puedes sacrificar hasta 2 cartas de tu mano o descarte. Aliado: roba 1 |

### 9.5 Wild (verde): combate alto, robo y descarte forzado

| Carta | Copias | Tipo | Coste | Def | Efecto |
|---|---|---|---|---|---|
| Spark | 3 | Acción (Spell) | 1 | — | +3 C. Un rival elegido descarta 1. Aliado: +2 C |
| Elven Gift | 3 | Acción (Elf) | 2 | — | +2 G. Puedes robar 1; si lo haces, descarta 1. Aliado: +4 C |
| Elven Curse | 2 | Acción (Elf Curse) | 3 | — | +6 C. Un rival elegido descarta 1. Aliado: +3 C |
| Nature's Bounty | 1 | Acción | 4 | — | +4 G. Aliado: un rival elegido descarta 1. Sacrificio: +4 C |
| Wolf Form | 1 | Acción (Wolf) | 5 | — | +8 C. Un rival elegido descarta 1. Sacrificio: un rival elegido descarta 1 |
| Rampage | 1 | Acción (Orc) | 6 | — | +6 C. Puedes robar hasta 2 y luego descartar la misma cantidad |
| Wolf Shaman | 2 | Campeón | 2 | 4 | Gasto: +2 C y +1 C por cada otra carta Wild tuya en juego |
| Orc Grunt | 2 | Campeón | 3 | 3 G | Gasto: +2 C. Aliado: roba 1 |
| Broelyn, Loreweaver | 1 | Campeón | 4 | 6 | Gasto: +2 G. Aliado: un rival elegido descarta 1 |
| Dire Wolf | 1 | Campeón | 5 | 5 G (?) | Gasto: +3 C. Aliado: +4 C |
| Cron, the Berserker | 1 | Campeón | 6 | 6 (?) | Gasto: +5 C. Aliado: roba 1 |
| Torgen Rocksplitter | 1 | Campeón | 7 | 7 G (?) | Gasto: +4 C. Un rival elegido descarta 1 |
| Grak, Storm Giant | 1 | Campeón | 8 | 7 G (?) | Gasto: +6 C. Puedes robar 1; si lo haces, descarta 1. Aliado: roba 1 y descarta 1 |

**Descartar por efecto de un rival.**

- **Juego físico:** el rival descarta durante el turno del jugador que jugó el efecto, en cuanto este se resuelve, eligiendo de la mano de 5 cartas que robó al final de su turno anterior. Así lo presenta la comparación oficial del juego digital, que cuenta como cambio que en el digital se descarte en el turno propio (D3 de `hero-realms-digital-vs-fisico.md`). **(?) No verificado en la hoja de reglas ni en las preguntas frecuentes:** la regla impresa no lo detalla. Una versión anterior de este documento decía "al comienzo de su turno siguiente"; eso describe la regla digital, no la física.
- **Regla del proyecto:** la digital (D3, RF-26 del diseño). El afectado elige qué descartar al comienzo de su propio turno. El momento exacto propuesto (después de la fatiga y antes de jugar nada, viendo su mano) está en `criterios/huecos-de-reglas.md` (P-04), pendiente de que lo confirme el humano.

### 9.6 Comprobación de recuento

- Imperial 20, Guild 20, Necros 20 y Wild 20 suman las 80 cartas de mercado.
- Mercado 80 + gemas 16 + iniciales 40 + marcadores 8 = 144. Cuadra con la caja.

## 10. Modos de juego oficiales

| Modo | Jugadores | Vida | Manos iniciales | Reglas clave |
|---|---|---|---|---|
| Duelo / Free-For-All | 2+ | 50 cada uno | 2 jugadores: 3 / 5. Con 3 o más: 3 / 4 / 5 / 5… | Cualquiera ataca a cualquiera. Gana el último en pie. |
| Hunter, First Blood | 3+ | 50 | 3 / 4 / 5… | Solo atacas o eliges como objetivo al jugador de tu izquierda. Puedes atacar a los campeones de tu izquierda y tu derecha. La partida termina con la primera eliminación y gana el jugador a la derecha del eliminado. |
| Hunter, Last One Standing | 3+ | 50 | 3 / 4 / 5… | Igual que el anterior, pero la partida sigue. Quien está a la derecha del eliminado gana 10 de vida y roba 1. |
| **Hydra (2 vs 2)** | 4 | **75 compartida** por equipo | Equipo que empieza: 3 cartas cada uno. El otro: 5. | Turno simultáneo del equipo. Cada jugador tiene su propio mazo, mano, reservas de oro y combate, y zona de juego. Los compañeros pueden juntar combate para aturdir a un campeón y juntar oro para comprar una carta. Un guardia de cualquiera de los dos protege a todo el equipo. Las cartas del compañero no activan tus aliados. |
| Hydra de 3 | 6 | 100 por equipo | Igual | Requiere una segunda caja o packs de personaje. |
| Emperor | 6 (3 vs 3) | Comandantes 50, Emperador 60 | Equipo A: 3. Equipo B: 5. | Los comandantes solo atacan al comandante de enfrente y, cuando este cae, al emperador. Los emperadores atacan a cualquiera. Pagando 1 G mueves una carta de tu descarte al de un compañero vecino. Si cae el emperador, su equipo pierde. |

## 11. Expansiones relevantes para el proyecto

### 11.1 Packs de personaje (Character Packs)

Hay cinco clases: Cleric, Fighter, Ranger, Thief y Wizard. Cada una reemplaza el mazo inicial genérico por uno propio, trae una **habilidad** reutilizable (skill, gasto con coste) y una **capacidad** de un solo uso (ability, sacrificio), y fija la vida inicial entre 50 y 60 según la clase.

- **Cleric:** cartas de curación y dos campeones pequeños.
- **Fighter:** mucha vida y daño; empieza con un guardia de 3 sin habilidad.
- **Ranger:** equilibrado; flechas que combinan con su arco para robar.
- **Thief:** mucho oro y poca vida; cuchillos de 2 de daño.
- **Wizard:** basado en acciones, con un gato guardia de 3 y la capacidad Fireball.

Su texto completo no está en este documento. **Pendiente** si se decide incluirlas.

### 11.2 Ancestry

Cinco razas (Dwarf, Elf, Ogre, Orc, Smallfolk), cada una con 4 cartas: una carta de raza con el modificador de vida, una habilidad racial y dos cartas que modifican el mazo inicial. Jugar sin raza equivale a ser humano.

### 11.3 Mazos de jefe (Boss Decks: Lich y Dragon), base para el modo 4 vs jefe

Reglas comunes:

- Un jugador controla al jefe contra un grupo de 1 a 5 héroes, cada uno con su pack de personaje.
- Juegan todos los héroes, uno por uno en sentido horario, y luego el jefe.
- Al empezar, cada héroe roba 3 cartas y el jefe roba su mano normal.
- **Jugadores cercanos:** los que están sentados al lado. Un héroe solo puede elegir como objetivo al jefe o a los jugadores cercanos.
- **Dar vida:** la vida que generas puedes dársela entera a un jugador cercano en lugar de quedártela. Cada ganancia de vida va completa a un solo jugador.
- **Héroe derrotado:**
  - no sale de la partida, pero se aturden todos sus campeones;
  - no juega turnos y deja de separar a sus vecinos, que pasan a ser cercanos entre sí;
  - una vez por ronda, un compañero puede tomar prestada una carta de su mano;
  - al empezar el turno del jefe, cada derrotado descarta su mano y roba una nueva.
- **Victoria:** el grupo gana si derrota al jefe; el jefe gana si derrota a todos los héroes.
- **Jefe contra jefe:** un jefe cuenta como 3 jugadores para los efectos que cuentan jugadores.

Reglas propias del **Lich**:

- **Soul Jars:** se reparten tantos frascos como héroes. Cada frasco fija la vida del Lich; al bajarla a 0 se destruye y se revela el siguiente. El último frasco da +30 de vida, y desde entonces el Lich hace una invocación al comienzo de cada turno.
- **Grimorio:** mazo de 10 esbirros. Los esbirros cuentan como campeones para los héroes, pero no para los efectos del Lich. Un esbirro aturdido vuelve al grimorio.
- **Prevenir descartes:** el Lich puede perder 4 de vida en lugar de descartar.
- **Dar un paso al frente (Step Up):** una vez por partida, un héroe puede retar al Lich. Durante el siguiente turno del Lich, este no puede atacar ni elegir como objetivo a ningún otro héroe, aunque sí a sus campeones.
- **Corromper la ciudad:** al barajar, si el Lich tiene 20 o más cartas activa la carta Corruption; con 30 o más le da la vuelta y pasa a su lado Control, con efectos más fuertes.
- **Enemigo vil:** los héroes deben intentar de buena fe destruir cada frasco. No pueden guardarse combate a propósito.

**Dragon:** la regla del grupo es la misma. El dragón se vuelve más fuerte con más héroes y tiene un mazo de tesoro (hoard) que se puede robar. **Pendiente:** leer su regla completa.

### 11.4 Campaña cooperativa (Ruin of Thandar y Lost Village)

De 1 a 5 jugadores contra "el Maestro", que es controlado por el juego. Aclaraciones oficiales útiles para una IA de jefe:

- **Ataque villano:** el Maestro gasta su combate en este orden:
  1. aturde a los guardias preparados, empezando por el de más defensa que pueda aturdir;
  2. derrota al jugador si le alcanza el combate;
  3. si no, aturde a los demás campeones, de mayor a menor defensa;
  4. el resto va como daño al jugador.
- Con dos o más cartas volteadas, primero se resuelven las habilidades del Maestro en orden y después las cartas en orden.
- Para el Maestro, los esbirros no cuentan como campeones.

## 12. Datos numéricos útiles para el equilibrio

### 12.1 Economía inicial

- Mazo inicial (10 cartas): **9 G** (7 Gold + Ruby) y **3 C** (Shortsword + Dagger).
- Mano media de 5 cartas: unos 4,5 G y 1,5 C.
- Un mazo de 10 cartas da exactamente 2 manos. Por eso las cartas compradas en los turnos 1 y 2 aparecen a partir del turno 3, cuando se baraja el descarte.
- El primer jugador roba 3 en su primer turno: con 2 o 3 Gold lo normal es comprar una Fire Gem o una carta de coste 1 a 3. El segundo jugador suele llegar a 4 o 5 G.

### 12.2 Campeones por facción

Datos del artículo oficial *Faction Breakdown*, comprobados con la lista de la sección 9:

| Facción | Campeones | Coste medio | Campeones de coste ≤4 | Defensa media | Defensa total de los de coste ≤4 | Defensa de guardias de coste ≤4 |
|---|---|---|---|---|---|---|
| Wild | 9 | 4,2 | 5 | 5 | 20 | 6 |
| Guild | 7 | 4,7 | 3 | 4,86 | 13 | 0 |
| Necros | 9 | 4,2 | 5 | 4,22 | 18 | 6 |
| Imperial | 9 | 4,1 | 6 | 4,44 | 23 | 12 |

### 12.3 Identidad de cada facción

Según el mismo artículo:

| Facción | Fuerte en | Débil en |
|---|---|---|
| Imperial | Vida, guardias baratos, partida temprana segura | Depende de Arkus y Domination para cerrar |
| Guild | Oro, aturdir y control del mazo (encima del mazo, a la mano) | Solo 3 guardias, ninguno barato. Sin curación. |
| Necros | Adelgazar el mazo con sacrificios, combate medio-alto | Difícil para principiantes. Campeones del montón. |
| Wild | Más combate, más defensa media, robo y descarte forzado | Casi sin oro (Broelyn es su único campeón de oro). Depende mucho de los aliados. |

### 12.4 Desequilibrios señalados por la comunidad

Son opiniones de una guía de Steam, no datos oficiales. Sirven como hipótesis para la fase de cambios:

- **Close Ranks** (3 G) se considera la carta más fuerte en relación a su coste: +5 C y +2 C por cada campeón.
- Se consideran débiles: **Man-at-Arms** (depende de tener otros guardias), **Bribe** (su aliado solo sirve para acciones), **Death Cultist**, **Street Thug** e **Intimidation**.
- **Myros** (5 G) es un guardia de defensa 3 y muere con una Fire Gem sacrificada.
- Las cartas de coste 1 se compran sobre todo al principio. Más tarde casi siempre conviene más otra carta.
- Un efecto general del diseño: comprar una carta revela otra en la fila, y esa puede ser mejor para el rival.

## 13. Preguntas abiertas para el clon

1. Confirmar los guardias marcados con **(?)** en la sección 9. Hasta confirmarlos, los criterios de aceptación no los usan como guardias.
2. ~~Cuándo se resuelve "un rival elegido descarta 1"~~: para el proyecto vale la regla digital (D3, RF-26). Queda solo confirmar la regla física (sección 9.5), que no afecta al MVP.
3. ~~Clases en el MVP~~: resuelto, el MVP usa el mazo inicial genérico (D-03 del diseño).
4. Leer la regla completa del Dragon y el texto de las cartas de los jefes, si el modo 4 vs jefe parte de ellos.
5. Confirmar qué dice la regla física cuando se agota el mazo de mercado en una partida competitiva (sección 8). No afecta al MVP.

## Fuentes

- [Reglas oficiales del set base (herorealms.com)](https://herorealms.com/base-game-rules) y la [hoja de reglas en PDF](https://cdn.shopify.com/s/files/1/2546/6116/files/rules-hero-realms.pdf), que incluye la lista de cartas con sus copias.
- [Preguntas frecuentes y aclaraciones oficiales](https://herorealms.com/rules).
- [Reglas multijugador oficiales](https://herorealms.com/multiplayer).
- [Reglas de los mazos de jefe: Lich (PDF)](https://www.herorealms.com/files/rules/HeroRealms_Boss_Rules_Lich_Web.pdf).
- [Faction Breakdown: Champions (blog oficial, Andrea Davis, 2018)](https://herorealms.com/news/faction-breakdown-champions).
- [Base de datos de cartas bedulem/api-hero-cards (GitHub)](https://github.com/bedulem/api-hero-cards), con coste, defensa y texto de 437 cartas, de ellas 67 del set base.
- [Lista de cartas con copias por facción (J.P. Queille)](http://jp.queill.free.fr/CCG/Listes/HR/L_HR.html).
- [Guía de Steam "Base Set Tier List" (Mr. Anderson, 2025)](https://steamcommunity.com/sharedfiles/filedetails/?id=3600287888): opinión de la comunidad.
- [Wikipedia: Hero Realms](https://en.wikipedia.org/wiki/Hero_Realms).

Comparación con el juego digital: [comparación oficial (Wise Wizard Games)](https://www.wisewizardgames.com/news/hero-realms-digital-game-comparison-with-the-physical-hero-realms-deckbuilding-game), resumida en `hero-realms-digital-vs-fisico.md`.

El contenido de las fuentes está parafraseado y resumido por motivos de licencia.
