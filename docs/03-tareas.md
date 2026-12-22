# 03 - Tareas

Estado: plan del MVP (T-004). Las tareas de las oleadas 2 en adelante se pueden partir o reordenar al cerrar el contrato (T-007); los cambios se anotan aquí.

Fuente de verdad del trabajo (seccion 7 de `01-pipeline-desarrollo.md`). Los requisitos (RF) y reglas (DR) citados estan en `02-diseno-solucion.md`.

## 1. Como se usa este documento

- Cada tarea tiene un ID (`T-NNN`), un agente dueño, sus dependencias y los requisitos que cubre.
- Estados: `pendiente`, `en curso`, `en revision`, `en PR`, `hecha`.
- Una tarea solo empieza cuando todas sus dependencias estan `hecha`.
- Todas las tareas de codigo pasan por el Revisor y el agente Git antes del PR. No se repite en cada fila.
- Las peticiones entre agentes se anotan en la seccion 4, con el formato `@agente: peticion`.

## 2. Oleadas

Las tareas de una misma oleada pueden correr en paralelo. Una oleada empieza cuando termina la anterior, salvo las dependencias indicadas.

```text
Oleada 0  Preparacion      dominio, plantilla, ADR, diseño, plan
Oleada 1  Base             criterios ─► contrato y ADR de sincronizacion ─► esqueletos ─► base de tests y jobs de CI
Oleada 2  Motor de reglas  cartas en JSON, turno, habilidades, combate, mercado, deshacer (backend/Rules/)
Oleada 3  Servidor e IA    vistas, validacion, tipos de partida, invitaciones, IA basica, simulador (backend/Server/, backend/Sim/)
Oleada 4  Cliente          menu, mesa, red, repeticion, historial (frontend/)
Oleada 5  Partida libre    sincronizacion entre los dos juegos (segun T-007)
Oleada 6  Integracion      E2E, ejecutable de Windows, prueba del humano
```

Al final de la oleada 4 ya se puede jugar una partida con tiempo, en red y contra la IA. La oleada 5 agrega la partida libre.

## 3. Lista de tareas

### Oleada 0: preparacion

| ID | Tarea | Agente | Depende de | Entregable | Estado |
|---|---|---|---|---|---|
| T-000 | Investigacion del dominio: reglas, cartas y diferencias del juego digital | Sesion principal | | `docs/negocio/hero-realms-referencia.md`, `docs/negocio/hero-realms-digital-vs-fisico.md` | hecha |
| T-001 | Adaptar la plantilla al stack: pipeline, agentes, permisos y controles de CI | Sesion principal | T-002 | `docs/01-pipeline-desarrollo.md`, `.kiro/agents/`, `scripts/ci/`, `.gitignore` | hecha |
| T-002 | ADR 001: stack y arquitectura (Godot 4.7.2 .NET, C#, anfitrion como servidor) | Arquitecto | T-000 | `docs/adr/001-stack-y-arquitectura.md` | hecha |
| T-003 | Documento de diseño de la solucion | Sesion principal | T-002 | `docs/02-diseno-solucion.md` | hecha |
| T-004 | Plan de tareas (este documento) | Sesion principal | T-003 | `docs/03-tareas.md` | hecha |

### Oleada 1: base

| ID | Tarea | Agente | Depende de | Cubre | Entregable | Estado |
|---|---|---|---|---|---|---|
| T-005 | Criterios de aceptacion del MVP (Dado/Cuando/Entonces), peticiones de la seccion 4 y nombres en español de las cartas | Negocio | T-004 | RF, DR, CL | `docs/negocio/criterios/`, `docs/negocio/nombres-de-cartas.md`, `docs/negocio/cartas-orden-importa.md` | hecha |
| T-006 | Instalar Godot 4.7.2 .NET y .NET SDK 10; fijar `global.json` (SDK 10.0.405) y cerrar la parte del SDK de DA-04 | Humano y sesion principal | T-002 | | `global.json` | hecha |
| T-007 | Contrato v1 (cierra DA-05): mensajes, vistas, errores, invitacion, resultado, esquema de cartas. ADR 002 de sincronizacion de la partida libre (DO-12) y enmienda del ADR 001 (seccion 4) | Arquitecto | T-005, T-006 | RF-01 a RF-09b, RF-27 a RF-31 | `contract/`, `docs/adr/`, `docs/02-diseno-solucion.md` (v2.1) | hecha |
| T-007b | Reproduccion de turnos como mecanismo principal de la partida libre (D-70 a D-73) | Arquitecto | T-007 | RF-09b | `contract/`, `docs/adr/002-sincronizacion-partida-libre.md`, `docs/02-diseno-solucion.md` (v2.2) | hecha |
| T-008 | Esqueleto del backend: solucion y proyectos `Rules`, `Protocol`, `Server`, `Sim`; build y formato en verde | Backend | T-007 | | `backend/` | hecha |
| T-009 | Esqueleto del frontend: proyecto Godot 4.7.2 .NET con `net10.0`, `IGameConnection` y `ICardRenderer` vacios, escena principal | Frontend | T-007 | | `frontend/` | hecha |
| T-010 | Base de tests del backend: xUnit (version exacta, cierra DA-04) y tests de aislamiento del ADR 001 seccion 5 | Tests | T-008, T-009 | RNF-04 | `backend/Tests/`, `frontend/tests/` | en PR |
| T-010b | Herramienta de pruebas de Godot: gdUnit4Net con `gdUnit4.test.adapter` 3.0.0 y `gdUnit4.api` 5.0.0 (decision del humano: sin prereleases), prueba en copia, tests de humo de la escena principal; peticion a Frontend para `HrTcg.csproj` | Tests y Frontend | T-010 | | `frontend/tests/`, `frontend/HrTcg.csproj` | pendiente |
| T-011 | Jobs de CI: `contract-lint` (comandos en `docs/planes/T-007-arquitecto.md` y versiones probadas en `docs/reviews/T-007.md`), y backend y frontend con los comandos de los planes de T-008 a T-010. Actualizar la seccion 2 de `docs/01-pipeline-desarrollo.md` con el formato del contrato (JSON Schema 2020-12) | Sesion principal (a pedido del humano) | T-010 | | `.github/workflows/ci.yml`, `docs/01-pipeline-desarrollo.md` | pendiente |

### Oleada 2: motor de reglas (`backend/Rules/`)

| ID | Tarea | Agente | Depende de | Cubre | Entregable | Estado |
|---|---|---|---|---|---|---|
| T-012 | Modelo de cartas y efectos en JSON; carga y validacion; las 80 cartas del mercado, las basicas y las gemas de fuego | Backend | T-013h | RF-40, DR-10 | `backend/Rules/` | pendiente |
| T-013a | F1 del ADR 003: estado de partida, azar con semilla y serializacion. Modelar desde el principio las cartas ocultas del rival (ADR 002, seccion 4) | Backend | T-011 | RNF-04 | `backend/Rules/` | pendiente |
| T-018a | Tests de F1 | Tests | T-013a | RNF-04 | `backend/Tests/Rules/` | pendiente |
| T-013b | F2 del ADR 003: recursos (oro y combate) | Backend | T-013a | DR-01 | `backend/Rules/` | pendiente |
| T-018b | Tests de F2 | Tests | T-013b | DR-01 | `backend/Tests/Rules/` | pendiente |
| T-013c | F3 del ADR 003: vida y tope de vida | Backend | T-013a | DR-02 | `backend/Rules/` | pendiente |
| T-018c | Tests de F3 | Tests | T-013c | DR-02 | `backend/Tests/Rules/` | pendiente |
| T-013d | F4 del ADR 003: daño, derrota y fin de partida | Backend | T-013c | RF-30, DR-03 | `backend/Rules/` | pendiente |
| T-018d | Tests de F4 | Tests | T-013d | RF-30, DR-03 | `backend/Tests/Rules/` | pendiente |
| T-013e | F5 del ADR 003: robo y rebarajado | Backend | T-013a | DR-21 | `backend/Rules/` | pendiente |
| T-018e | Tests de F5 | Tests | T-013e | DR-21 | `backend/Tests/Rules/` | pendiente |
| T-013f | F6 del ADR 003: preparacion de partida con catalogo minimo de las 4 cartas iniciales. La mano inicial depende del orden de turno tras el sorteo | Backend | T-013c, T-013e | RF-10 a RF-12 | `backend/Rules/` | pendiente |
| T-018f | Tests de F6 | Tests | T-013f | RF-10 a RF-12 | `backend/Tests/Rules/` | pendiente |
| T-013g | F7 del ADR 003: fin del turno, descarte y robo. Deja el estado sin iniciar el turno siguiente | Backend | T-013b, T-013e | DR-20, DR-21 | `backend/Rules/` | pendiente |
| T-018g | Tests de F7 | Tests | T-013g | DR-20, DR-21 | `backend/Tests/Rules/` | pendiente |
| T-013h | F8 del ADR 003: comienzo del turno (contador, fatiga, derrota, descartes pendientes), conecta `BeginTurn` y cierra el bloque 1 | Backend | T-013d, T-013f, T-013g | RF-25, DR-04, DR-07, DR-08 | `backend/Rules/` | pendiente |
| T-018h | Tests de F8 y test de humo del bloque 1 | Tests | T-013h | RF-25, DR-04, DR-07, DR-08 | `backend/Tests/Rules/` | pendiente |
| T-014 | Habilidades: principal, gasto, aliado, sacrificio, preparar, elecciones, automaticas | Backend | T-012 | RF-20, RF-22, RF-23, DR-11 a DR-16 | `backend/Rules/` | pendiente |
| T-015 | Combate, aturdir y guardias | Backend | T-014 | DR-30 a DR-35 | `backend/Rules/` | pendiente |
| T-016 | Mercado y compras, mercado agotado y multiplicador, descarte forzado. La vida, la fatiga y el fin de partida pasaron al bloque 1 (T-013c, T-013d, T-013h) | Backend | T-015 | RF-26, DR-05, DR-06, DR-22 a DR-24 | `backend/Rules/` | pendiente |
| T-017 | Registro del turno, deshacer y puntos sin retorno | Backend | T-016 | RF-27, RF-28, DR-50 a DR-53 | `backend/Rules/` | pendiente |
| T-018 | Tests del motor, partes 2 a 5 del ADR 003: cada DR y CL restante, una prueba por carta, guardar y restaurar, deshacer. El bloque 1 se prueba en T-018a a T-018h | Tests | T-012 (empieza en paralelo y sigue a T-014 a T-017) | DR, CL | `backend/Tests/` | pendiente |

### Oleada 3: servidor de partida e IA (`backend/Server/`, `backend/Sim/`)

| ID | Tarea | Agente | Depende de | Cubre | Entregable | Estado |
|---|---|---|---|---|---|---|
| T-019 | Servidor de partida: sesiones, validacion de jugadas, vistas filtradas, eventos, resultado | Backend | T-017 | RF-21, RF-31, DR-40, DR-41 | `backend/Server/` | pendiente |
| T-020 | Tipos de partida y relojes: tiempo por turno, tiempo agotado, desconexion, pausa, 48 horas | Backend | T-019 | RF-05 a RF-09 | `backend/Server/` | pendiente |
| T-021 | Invitaciones: tokens de un solo uso, union, credencial para volver a unirse | Backend | T-019 | RF-01 a RF-04, RNF-03 | `backend/Server/` | pendiente |
| T-022 | IA basica y simulador por consola | Backend | T-019 | RF-41 a RF-43, RNF-05 | `backend/Ai/`, `backend/Sim/` (D-52) | pendiente |
| T-023 | Tests del servidor, de la IA y del simulador | Tests | T-019 (sigue a T-020 a T-022) | CL-11 a CL-14, CL-17, CL-18 | `backend/Tests/` | pendiente |

### Oleada 4: cliente (`frontend/`)

| ID | Tarea | Agente | Depende de | Cubre | Entregable | Estado |
|---|---|---|---|---|---|---|
| T-024 | Menu: nombre del jugador, crear partida (tipo y tiempo), unirse, jugar contra la IA | Frontend | T-011 | RF-01 a RF-03, RF-07, RF-43, RNF-08 | `frontend/` | pendiente |
| T-025 | Mesa de juego con arte provisional: mano, mercado, campeones, recursos, elecciones, fin de turno con avisos | Frontend | T-024 | RF-20 a RF-24, RNF-06, RNF-07 | `frontend/` | pendiente |
| T-026 | Red: ENet con DTLS para el invitado, conexion en memoria para el anfitrion y la IA, modo `--headless` | Frontend | T-021, T-025 | RF-01 a RF-05, RNF-02, RNF-03 | `frontend/` | pendiente |
| T-027 | Registro, repeticion del turno del rival, deshacer, desconexion y pausa en pantalla | Frontend | T-026 | RF-05, RF-05b, RF-27, RF-27b, RF-28 | `frontend/` | pendiente |
| T-028 | Fin de partida e historial de resultados en `user://` | Frontend | T-026 | RF-30 a RF-32 | `frontend/` | pendiente |
| T-029 | Tests del cliente contra un servidor falso | Tests | T-024 (sigue a T-025 a T-028) | | `frontend/tests/` | pendiente |

### Oleada 5: partida libre

| ID | Tarea | Agente | Depende de | Cubre | Entregable | Estado |
|---|---|---|---|---|---|---|
| T-030 | Sincronizacion de la partida libre en el backend: registro del turno, movimientos pendientes, deteccion de copias distintas. Mecanismo principal: reproduccion de turnos (ADR 002, D-70, D-73) | Backend | T-028 y el ADR de T-007 | RF-09, RF-09b, CL-20, CL-21 | `backend/` | pendiente |
| T-031 | Partida libre en el cliente: lista de partidas en curso, envio y recepcion de turnos | Frontend | T-030 | RF-09b, RF-27b | `frontend/` | pendiente |
| T-032 | Tests de la partida libre | Tests | T-030 | CL-20, CL-21 | `backend/Tests/`, `frontend/tests/` | pendiente |

### Oleada 6: integracion

| ID | Tarea | Agente | Depende de | Cubre | Entregable | Estado |
|---|---|---|---|---|---|---|
| T-033 | E2E: anfitrion e invitado juegan una partida con semilla fija hasta el final; partida libre con un turno pendiente | Tests | T-031 | | `e2e/` | pendiente |
| T-034 | Ejecutable de Windows y guia para jugar (abrir puerto o Tailscale, invitar) | Frontend y Arquitecto (`README.md`) | T-033 | RNF-01 | `frontend/`, `README.md` | pendiente |
| T-035 | Prueba del MVP por el humano: partida en red con un amigo y contra la IA | Humano | T-034 | | Notas en `docs/reviews/T-035.md` | pendiente |

## 4. Peticiones entre agentes

Estado al cierre de T-007: las peticiones a @negocio quedaron atendidas en T-005 y las peticiones a @arquitecto en T-007, salvo DA-08 (validación del certificado DTLS), que sigue abierta en el ADR 001. Se conservan abajo como traza.

- @negocio (T-005): resolver la contradicción sobre el descarte forzado entre `hero-realms-referencia.md` (sección 9.5) y `hero-realms-digital-vs-fisico.md` (D3), y cerrar la sección 4 de este último (estado del MVP, D6 y D8 sin clases, daño de la fatiga). Ver `docs/reviews/T-001.md`, sugerencias 3 y 5.
- @negocio (T-005), desde la revisión de T-003 (`docs/reviews/T-003.md`):
  - Corregir `hero-realms-referencia.md` sección 8 según DR-05 y DR-23 de `02-diseno-solucion.md`: la fila puede quedar con huecos y el mazo de mercado no se rehace.
  - En `hero-realms-digital-vs-fisico.md` sección 4, la IA básica y el juego contra ella entran en el MVP (D-22), y el temporizador entra con otra forma (D-09).
  - Escribir como DR o criterios: orden de resolución de los efectos de una carta y de varias habilidades automáticas a la vez; orden al comenzar el turno entre fatiga, descartes pendientes y comprobación de derrota; si un turno perdido cuenta para el turno 40 y para el paso a x3; qué pasa con los descartes pendientes si se agota el tiempo; que el modificador de compra caduca al final del turno y cómo se combina DR-16 con un modificador limitado a un tipo de carta (Bribe); que el rebarajado del mazo vale para cualquier robo del turno; si se pueden aturdir campeones propios.
  - Proponer los nombres en español de las cartas (D-13).
- @arquitecto (T-007), desde la revisión de T-003:
  - Resolver con el humano DO-12 de `02-diseno-solucion.md` (sincronización de la partida libre entre los dos juegos, RF-09b y D-21) y registrarlo en un ADR nuevo o en una enmienda del ADR 001 (hoy la opción C está descartada). Incluye: guardado en `user://` de cada jugador, movimientos pendientes, detección de copias que no coinciden, y el reloj de 48 horas y el temporizador por turno fuera de `backend/Rules/`. Para la partida con tiempo, la credencial para volver a unirse (DA-09).
  - Decidir dónde vive la IA básica (RF-42, RF-43): fuera del cliente, recibiendo la vista filtrada del jugador, y reutilizable por `backend/Sim/`.
  - Cerrar DA-10 con D-14 y RNF-08 (UUID local generado en el primer arranque).
  - Tener en cuenta que RF-01 depende de DA-11 y RNF-03 de DA-08.

## 5. Notas

- T-000, T-001 y T-002 se entregaron juntas en el PR de `chore/T-001-adaptar-plantilla`. T-000 no es una tarea de código y no tiene plan propio; su traza es ese PR.
- La oleada 4 empieza en paralelo con la 2 y la 3: el cliente trabaja contra un servidor falso que devuelve DTOs del contrato. Solo T-026 espera al servidor real (T-021).
- Tests empieza cada oleada en paralelo con Backend o Frontend, desde los criterios de T-005, sin mirar la implementación.
- Las tareas de Backend de la oleada 2 son secuenciales porque tocan el mismo motor. Si alguna resulta grande, se parte (por ejemplo T-012 por facción).
- Cambiar valores de equilibrio de las cartas no es una tarea del MVP; queda para después, con el simulador.
- Tests escribe desde `docs/negocio/`, sin mirar la implementacion.
- Cada tarea que crea una capa añade sus jobs de CI pendientes (seccion 11 de `01-pipeline-desarrollo.md`).
