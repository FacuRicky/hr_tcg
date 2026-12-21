# Cartas con la marca "orden importa"

Estado: T-005, v3 (cierre), por las decisiones H-12 y H-13 del humano (reemplazan la lista de H-5). Dueño: agente Negocio. La sección 1 es decisión del humano. La sección 2 es la interpretación I-2, aprobada por el humano.

La marca es un dato oculto de la definición de la carta: el jugador no la ve. La llevan solo las cartas que sacrifican **otra** carta de la mano o del descarte. Motivo: el jugador puede querer sacrificar una carta que todavía está en su mano, y "Jugar todas" la jugaría antes. El motivo no es la irreversibilidad: desde el cierre de T-005, sacrificar cualquier carta se puede deshacer mientras no termine el turno (H-12). Si al pulsar "Jugar todas" hay en la mano alguna carta con la marca, la acción del botón se cancela sin jugar nada y esas cartas se resaltan; si una carta con la marca entra en la mano mientras el botón está jugando (por un robo), el botón se detiene ahí y la resalta (H-13, con la interpretación I-4; criterios CA-138, CA-139 y CA-150 de `criterios/turno-y-habilidades.md`).

Los valores de las cartas son los de `hero-realms-referencia.md`, sección 9. Los nombres en español, los de `nombres-de-cartas.md`.

## 1. Llevan la marca (decisión del humano, H-12 y H-13)

| Carta | Nombre | Efecto que sacrifica otra carta |
|---|---|---|
| Death Touch | Toque mortal | Al jugarla: puedes sacrificar una carta de tu mano o descarte |
| The Rot | La podredumbre | Al jugarla: puedes sacrificar una carta de tu mano o descarte |
| Dark Reward | Recompensa oscura | Al jugarla: puedes sacrificar una carta de tu mano o descarte |
| Life Drain | Drenar vida | Al jugarla: puedes sacrificar una carta de tu mano o descarte |
| Lys, the Unseen | Lys la Invisible | Gasto: puedes sacrificar una carta de tu mano o descarte; si lo haces, +2 C más |
| Krythos, Master Vampire | Krythos, señor vampiro | Gasto: puedes sacrificar una carta de tu mano o descarte; si lo haces, +3 C más |
| Tyrannor, the Devourer | Tyrannor el Devorador | Gasto: puedes sacrificar hasta 2 cartas de tu mano o descarte |

En Lys, Krythos y Tyrannor el sacrificio está en el gasto, que es manual (H-8). La marca sirve igual: el jugador puede querer jugar el campeón primero y usar su gasto sobre una carta que todavía está en la mano.

Sacrificar otra carta con cualquiera de estas siete cartas se puede deshacer mientras no termine el turno y no haya un punto sin retorno posterior (H-12, CA-518).

## 2. Sin marca (interpretación I-2, aprobada por el humano)

En la versión anterior Negocio propuso marcarlas. Con H-13 quedan sin marca. Motivo común: el jugador puede jugarlas a mano en el orden que quiera, y el botón "Jugar todas" no les quita opciones que la regla quiera proteger.

| Carta | Nombre | Motivo para no marcarla |
|---|---|---|
| Fire Gem | Gema de fuego | Autosacrificio (H-8): se puede usar al final del turno y deshacer; el orden no importa. |
| Influence | Influencia | Autosacrificio (H-8), igual que Fire Gem. |
| Word of Power | Palabra de poder | Autosacrificio (H-8). |
| Fire Bomb | Bomba de fuego | Autosacrificio (H-8). |
| Nature's Bounty | Abundancia | Autosacrificio (H-8). |
| Wolf Form | Forma de lobo | Autosacrificio (H-8). |
| Recruit | Leva | Cuenta campeones; con I-1 se recalcula al entrar campeones, así que el orden no cambia el resultado. |
| Close Ranks | Cerrar filas | Igual que Recruit (I-1). |
| Kraka, High Priest | Kraka, sumo sacerdote | Su aliado cuenta campeones; igual que Recruit (I-1). |
| Rally the Troops | Arenga | Su aliado prepara un campeón; el jugador decide si usa el gasto antes de jugarla (CA-110). |
| Domination | Dominio | Igual que Rally the Troops. |
| Bribe | Soborno | El orden entre modificadores de compra lo decide el jugador jugando a mano (DR-16, CA-306). |
| Deception | Engaño | Igual que Bribe. |
| Rasmus, the Smuggler | Rasmus el Contrabandista | Igual que Bribe. |
| Elven Gift | Don élfico | Descarta de la propia mano, pero no es un sacrificio: la carta descartada vuelve al mazo al barajar. |
| Rampage | Estampida | Igual que Elven Gift. |
| Grak, Storm Giant | Grak, gigante de la tormenta | Igual que Elven Gift. |
| Smash and Grab | Atraco | Elige del descarte, no de la mano. |
| Command | Al mando | Solo roba; el robo ya es un punto sin retorno (DR-50). |
| Death Threat | Amenaza de muerte | Roba y su aliado elige un objetivo rival; no toca la mano. |

## 3. Resto de las cartas

El resto del set base, incluidas Gold (Oro), Ruby, Dagger, Shortsword, las cartas de descarte forzado (Spark, Elven Curse, Broelyn, Torgen) y las de aliado que roban (Dark Energy, Orc Grunt, Rayla, Cristov, Parov, Varrick, Cron, Hit Job), no lleva la marca.

## 4. Recuento

- Con la marca: 7 de las 59 cartas distintas (54 del mercado y 5 básicas).
- Sin marca, con motivo en la sección 2: 20.

## 5. Notas para el contrato

- La marca va en el JSON de cartas, con valor por defecto "sin marca", y se cambia sin recompilar (RF-40).
- El jugador no ve la marca. Lo que ve es el resultado: el botón que no juega nada (o se detiene) y las cartas resaltadas. Para no calcular reglas en el cliente (ADR 001, regla 2), Negocio sugiere que el servidor resuelva "Jugar todas" como una jugada y envíe en la vista qué cartas resaltar. Lo decide el Arquitecto (petición 11 de `criterios/trazabilidad.md`, sección 6).
