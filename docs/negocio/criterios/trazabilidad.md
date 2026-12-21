# Trazabilidad: requisitos, reglas y casos límite → criterios

Estado: v2 (T-005, con las aclaraciones H-1 a H-7 del humano). Fuente de los ID: `docs/02-diseno-solucion.md`. Las propuestas P-01 a P-18 y las aclaraciones H-1 a H-7 están en `huecos-de-reglas.md`.

Archivos: `partida-y-red.md` (CA-001 a CA-028), `turno-y-habilidades.md` (CA-101 a CA-143), `combate-y-guardias.md` (CA-201 a CA-212), `mercado.md` (CA-301 a CA-316), `fin-de-partida.md` (CA-401 a CA-411), `deshacer-y-registro.md` (CA-501 a CA-517), `ia.md` (CA-601 a CA-615), `partida-libre.md` (CA-701 a CA-711), `huecos-de-reglas.md` (CA-801 a CA-814).

## 1. Requisitos funcionales

| RF | Criterios |
|---|---|
| RF-01 | CA-001 |
| RF-02 | CA-003, CA-004, CA-005 |
| RF-03 | CA-003, CA-007 |
| RF-04 | CA-008 |
| RF-05 | CA-012, CA-013, CA-014, CA-015, CA-016, CA-018, CA-020, CA-708 |
| RF-05b | CA-017 |
| RF-06 | CA-021, CA-022 |
| RF-07 | CA-001, CA-002, CA-009, CA-709 |
| RF-08 | CA-010, CA-011, CA-013, CA-805, CA-806 |
| RF-09 | CA-703, CA-704, CA-706, CA-707 |
| RF-09b | CA-701, CA-702, CA-705, CA-708, CA-709, CA-710, CA-711 |
| RF-10 | CA-101, CA-102 |
| RF-11 | CA-103, CA-602 |
| RF-12 | CA-104 |
| RF-20 | CA-105, CA-141 |
| RF-21 | CA-025, CA-106 |
| RF-22 | CA-112, CA-117, CA-802, CA-803, CA-804 (con el texto corregido por H-3, H-4 y H-7: petición 7) |
| RF-23 | CA-109, CA-119, CA-120, CA-121, CA-122, CA-140, CA-606, CA-611, CA-801, CA-804 |
| RF-24 | CA-125, CA-126, CA-135, CA-142 |
| RF-25 | CA-010, CA-127, CA-128, CA-129, CA-143 |
| RF-26 | CA-131, CA-132, CA-133, CA-134, CA-515, CA-806, CA-807 |
| RF-27 | CA-514, CA-515, CA-702 |
| RF-27b | CA-516, CA-517, CA-702, CA-711 |
| RF-28 | CA-501, CA-502, CA-503, CA-504, CA-507, CA-508, CA-509, CA-513, CA-711, CA-812 |
| RF-30 | CA-015, CA-016, CA-021, CA-403, CA-408, CA-409, CA-703, CA-704 |
| RF-31 | CA-410 |
| RF-32 | CA-411, CA-705 |
| RF-40 | CA-102, CA-601, CA-602 |
| RF-41 | CA-603, CA-604, CA-605 |
| RF-42 | CA-605, CA-606, CA-607, CA-608, CA-609, CA-610, CA-611, CA-612, CA-615 |
| RF-43 | CA-613, CA-614 |

### 1.1 Aclaraciones del humano (H-1 a H-7)

Pendientes de pasar al diseño como RF o DR (peticiones 7 a 12).

| H | Criterios |
|---|---|
| H-1 | CA-022, CA-134, CA-143 |
| H-2 | CA-135, CA-136, CA-137, CA-139, CA-140, CA-814 |
| H-3 | CA-107, CA-136, CA-140, CA-801, CA-804 |
| H-4 | CA-109, CA-110, CA-111, CA-112, CA-117, CA-125, CA-139, CA-141, CA-142, CA-615, CA-803 |
| H-5 | CA-137, CA-138, CA-139, CA-814 y `../cartas-orden-importa.md` |
| H-6 | CA-143 |
| H-7 (pendiente de confirmar) | CA-110, CA-112, CA-139, CA-802, CA-803, CA-804, CA-814 |

## 2. Reglas de dominio

| DR | Criterios |
|---|---|
| DR-01 | CA-106, CA-127 |
| DR-02 | CA-401, CA-402, CA-602 |
| DR-03 | CA-403, CA-404, CA-405, CA-406, CA-510, CA-807, CA-813 |
| DR-04 | CA-210, CA-313, CA-406, CA-407, CA-805, CA-807 |
| DR-05 | CA-309, CA-310, CA-313, CA-316, CA-805 |
| DR-06 | CA-311, CA-312, CA-313, CA-314, CA-315 |
| DR-10 | CA-107, CA-108 |
| DR-11 | CA-108, CA-109, CA-110, CA-111, CA-141 |
| DR-12 | CA-112, CA-113, CA-114, CA-115, CA-116, CA-802 |
| DR-13 | CA-117, CA-118, CA-119, CA-142, CA-304, CA-503 |
| DR-14 | CA-124, CA-207 (con carta de prueba) |
| DR-15 | CA-123 |
| DR-16 | CA-306, CA-307, CA-308, CA-809 |
| DR-20 | CA-124, CA-127, CA-142, CA-308 |
| DR-21 | CA-128, CA-129, CA-130, CA-505, CA-810, CA-811 |
| DR-22 | CA-301, CA-302, CA-305 |
| DR-23 | CA-301, CA-309, CA-310 |
| DR-24 | CA-303, CA-304, CA-809 |
| DR-30 | CA-204 |
| DR-31 | CA-203, CA-204, CA-205, CA-206, CA-212, CA-311, CA-314, CA-508 |
| DR-32 | CA-201, CA-202, CA-204, CA-207, CA-208, CA-609 |
| DR-33 | CA-209 (con carta de prueba), CA-210 |
| DR-34 | CA-208, CA-801, CA-804, CA-808 |
| DR-35 | CA-201, CA-211, CA-808 |
| DR-40 | CA-025, CA-143 |
| DR-41 | CA-026, CA-027, CA-143, CA-514, CA-614, CA-710 |
| DR-50 | CA-504, CA-505, CA-506, CA-811, CA-812 |
| DR-51 | CA-507 |
| DR-52 | CA-405, CA-510, CA-511 |
| DR-53 | CA-023, CA-511, CA-512 |

## 3. Casos límite

| CL | Criterios |
|---|---|
| CL-01 | CA-130 |
| CL-02 | CA-309, CA-310 |
| CL-03 | CA-304 |
| CL-04 | CA-133 |
| CL-05 | CA-132 |
| CL-06 | CA-123 |
| CL-07 | CA-403 |
| CL-08 | CA-401 |
| CL-09 | CA-205 |
| CL-10 | CA-111 |
| CL-11 | CA-006, CA-023, CA-024, CA-134, CA-202, CA-405, CA-512 |
| CL-12 | CA-004, CA-005 |
| CL-13 | CA-013 |
| CL-14 | CA-019, CA-020, CA-409, CA-701 |
| CL-15 | CA-306, CA-307 |
| CL-16 | CA-212 (parcial: ver petición 2) |
| CL-17 | CA-011, CA-806 |
| CL-18 | CA-017 (solo la parte con tiempo: ver petición 1) |
| CL-19 | CA-314 |
| CL-20 | CA-706 |
| CL-21 | CA-701 |
| CL-22 | CA-503 |
| CL-23 | CA-504 |
| CL-24 | CA-506 |
| CL-25 | CA-508 |
| CL-26 | CA-510 |

## 4. Requisitos no funcionales con comportamiento observable

| RNF | Criterios |
|---|---|
| RNF-03 | CA-004, CA-005, CA-006 |
| RNF-04 | CA-603, CA-604, CA-612 |
| RNF-07 | CA-028 y `../nombres-de-cartas.md` |
| RNF-08 | CA-007 |

## 5. Sin cubrir o cubierto en parte

- **RNF-01, RNF-02, RNF-05 y RNF-06** no tienen criterio en Dado/Cuando/Entonces: son de plataforma, rendimiento y accesibilidad, y se miden en las tareas del cliente y del simulador (CA-605 pide las 1.000 partidas sin errores, pero no el ritmo de RNF-05).
- **CL-16** queda cubierto solo en la forma que se puede dar en 1 contra 1 (petición 2).
- **CL-18** queda cubierto solo para la partida con tiempo (petición 1).
- **DR-14 y DR-33** (efectos sin objetivo) se cubren con cartas de prueba, porque el set base no tiene cartas que los usen.
- Los criterios que dependen de una propuesta (CA-010 y CA-135 por P-17, CA-011 por P-06, CA-017, CA-022 y CA-134 por P-18, CA-131 por P-04, CA-140 y CA-814 por P-16, CA-211 por P-09, CA-306, CA-307 y CA-308 por P-07, CA-610, CA-611, CA-615 por P-15, CA-707 y CA-802 a CA-814) quedan pendientes de que el humano confirme P-01 a P-18. CA-801 ya no depende de una propuesta: lo cubre H-3.
- Los criterios que dependen de H-7 (ver 1.1) quedan pendientes de que el humano confirme H-7.
- La lista de cartas con la marca "orden importa", salvo las de sacrificio, es propuesta (`../cartas-orden-importa.md`, secciones 2 y 3). CA-814 supone que Orc Grunt no la lleva.

## 6. Peticiones al Arquitecto

1. **CL-18** dice "libre, juega el que volvió", pero en la partida libre no hay pausa (RF-09b, D-21). Quitar esa parte o reescribirla para la partida libre.
2. **CL-16** no puede ocurrir en 1 contra 1: solo el jugador activo ataca y no puede atacar a sus campeones (DR-35). Reformularlo como "un campeón aturdido en el turno siguiente a entrar en juego" o dejarlo para 2 contra 2.
3. Si el humano aprueba las propuestas, pasarlas al diseño: P-01 a P-03 como regla nueva de orden de resolución (por ejemplo DR-17); P-04 y P-05 como regla de comienzo del turno y cierre de DO-04; P-06 en RF-08; P-07 en DR-16; P-08 en DR-21; P-09 en DR-34 o DR-35; P-10 en DR-50; P-11 y P-12 en RF-42; P-13 en RF-05b; P-14 en RF-09; P-15 a P-18 según las peticiones 8 y 12. P-01 ya está aceptada en parte por H-3.
4. **RF-27b** dice "cuando el rival termina su turno" y a la vez "en una partida con tiempo lo ve mientras ocurre". Aclarar que en la partida con tiempo se ve en vivo y además se puede repetir al terminar (así lo pide CA-516).
5. **Cartas de prueba:** el esquema de cartas de T-007 debería permitir cargar cartas solo para tests (PRUEBA-Terremoto y PRUEBA-Emboscada de los datos de ejemplo) para probar DR-14 y DR-33.
6. **Nombres de facciones:** `../nombres-de-cartas.md` propone nombres en español para las facciones; si el humano los aprueba, usarlos en el diseño y el contrato.
7. **Reescribir RF-22 según H-3, H-4 y H-7** (`huecos-de-reglas.md`, sección 0). Texto propuesto: "Los efectos de arriba de una carta se aplican solos al jugarla, en el orden escrito. Las habilidades de aliado se aplican solas en cuanto hay en juego otra carta de la misma facción. Si un efecto pide elegir, se pregunta en ese momento. El gasto de los campeones y el sacrificio son acciones accionables: opcionales y manuales, se usan en cualquier momento del turno propio o no se usan; preparar un campeón vuelve a habilitar su gasto." Ajustar con eso D-24 y D-05 (D4 queda solo para los aliados) y RF-24 (el aviso de fin de turno nombra las acciones accionables sin usar y el jugador puede terminar igual). Mientras H-7 no esté confirmado, dejar el aliado automático marcado como pendiente.
8. **RF nuevo para H-2:** no se puede terminar el turno con cartas en la mano; se juegan de a una en cualquier orden o con el botón "Jugar todas", que las juega en el orden de la mano. Agregar "Jugar todas" a las jugadas (intenciones) de la sección 7 y a los mensajes de la sección 8. Si se aprueban, incluir P-16 (robos y elecciones durante "Jugar todas") y P-17 (el tiempo agotado sigue descartando la mano, RF-08).
9. **RF nuevo para H-5:** mientras haya en la mano una carta con la marca "orden importa", "Jugar todas" está deshabilitado y esas cartas se resaltan; sin ninguna, el botón vuelve a funcionar. La marca no se muestra al jugador.
10. **RF nuevo para H-6:** la mano siguiente se roba al terminar el turno propio (RF-25) y su dueño la ve durante el turno del rival; el rival ve solo la cantidad (DR-40, DR-41).
11. **Marca "orden importa" en el modelo y el contrato:** agregar el dato a "Definición de carta" (sección 7 del diseño) y al esquema de cartas del contrato (T-007), con valor por defecto "sin marca" y cargable desde JSON (RF-40). Para no calcular reglas en el cliente (ADR 001, regla 2), se sugiere que la vista del jugador traiga si "Jugar todas" está disponible y qué cartas resaltar, en lugar de la marca. Valores: `../cartas-orden-importa.md`.
12. **H-1 en las reglas:** agregar a RF-20 o como DR nueva que solo actúa el jugador activo y que ningún efecto pide jugar o elegir al rival durante el turno del otro. Si el humano aprueba P-18, aclarar en RF-06 que rendirse sigue permitido fuera del turno propio. Si aprueba P-15, completar RF-42 con el orden de las jugadas de la IA.
