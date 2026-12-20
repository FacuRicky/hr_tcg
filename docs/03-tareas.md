# 03 - Tareas

Estado: esqueleto. Lo completa la sesion principal despues del diseño.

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
Oleada 0  Preparacion      (agentes, plantilla de PR, controles de CI)
Oleada 1  Base             criterios ─► contrato ─► esqueletos de backend y frontend ─► base de tests
Oleada 2+ Funcionalidad    por area, de a una oleada
Oleada N  Integracion      E2E y documentacion final
```

## 3. Lista de tareas

### Oleada 0: preparacion

| ID | Tarea | Agente | Depende de | Entregable | Estado |
|---|---|---|---|---|---|
| T-000 | Investigacion del dominio: reglas, cartas y diferencias del juego digital | Sesion principal | | `docs/negocio/hero-realms-referencia.md`, `docs/negocio/hero-realms-digital-vs-fisico.md` | hecha |
| T-001 | Adaptar la plantilla al stack: pipeline, agentes, permisos y controles de CI | Sesion principal | T-002 | `docs/01-pipeline-desarrollo.md`, `.kiro/agents/`, `scripts/ci/`, `.gitignore` | hecha |
| T-002 | ADR 001: stack y arquitectura (Godot 4.7.2 .NET, C#, anfitrion como servidor) | Arquitecto | T-000 | `docs/adr/001-stack-y-arquitectura.md` | hecha |
| T-003 | Documento de diseño de la solucion | Sesion principal | T-002 | `docs/02-diseno-solucion.md` | hecha |
| T-004 | Plan de tareas (este documento) | Sesion principal | T-003 | `docs/03-tareas.md` | pendiente |

### Oleada 1: base

| ID | Tarea | Agente | Depende de | Cubre | Entregable | Estado |
|---|---|---|---|---|---|---|
| T-005 | Criterios de aceptacion del MVP (Dado/Cuando/Entonces) | Negocio | T-004 | RF y DR | `docs/negocio/` | pendiente |
| T-006 | Instalar Godot 4.7.2 .NET y .NET SDK 10; fijar `global.json` (SDK 10.0.405) y cerrar la parte del SDK de DA-04 | Humano y sesion principal | T-002 | | `global.json` | en PR |
| T-007 | Contrato v1 (cierra DA-05) y enmienda del ADR 001 pedida en la sección 4 | Arquitecto | T-005, T-006 | | `contract/`, `docs/adr/` | pendiente |
| T-008 | Esqueleto del backend | Backend | T-007 | | `backend/` | pendiente |
| T-009 | Esqueleto del frontend | Frontend | T-007 | | `frontend/` | pendiente |
| T-010 | Base de tests | Tests | T-008, T-009 | | Configuracion de tests | pendiente |

## 4. Peticiones entre agentes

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

- T-000, T-001 y T-002 se entregan juntas en el PR de `chore/T-001-adaptar-plantilla`: por eso dependen entre sí estando en PR a la vez. T-000 no es una tarea de código y no tiene plan propio; su traza es este PR.

- Frontend empieza en paralelo con Backend porque trabaja contra mocks generados desde el contrato.
- Tests escribe desde `docs/negocio/`, sin mirar la implementacion.
- Cada tarea que crea una capa añade sus jobs de CI pendientes (seccion 11 de `01-pipeline-desarrollo.md`).
