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
| T-001 | Documento de pipeline (adaptar `01-pipeline-desarrollo.md` al proyecto) | Sesion principal | | `docs/01-pipeline-desarrollo.md` | pendiente |
| T-002 | Documento de diseño de la solucion | Sesion principal | T-001 | `docs/02-diseno-solucion.md` | pendiente |
| T-003 | Plan de tareas (este documento) | Sesion principal | T-002 | `docs/03-tareas.md` | pendiente |
| T-004 | Ajustar agentes, permisos y controles de CI al stack | Sesion principal | T-002 | `.kiro/`, `scripts/ci/`, `.github/` | pendiente |

### Oleada 1: base

| ID | Tarea | Agente | Depende de | Cubre | Entregable | Estado |
|---|---|---|---|---|---|---|
| T-005 | Criterios de aceptacion del MVP (Dado/Cuando/Entonces) | Negocio | T-004 | RF y DR | `docs/negocio/` | pendiente |
| T-006 | ADR de stack y librerias, con versiones fijadas | Arquitecto | T-004 | | `docs/adr/001-stack.md` | pendiente |
| T-007 | Contrato v1 | Arquitecto | T-005, T-006 | | `contract/` | pendiente |
| T-008 | Esqueleto del backend | Backend | T-007 | | `backend/` | pendiente |
| T-009 | Esqueleto del frontend | Frontend | T-007 | | `frontend/` | pendiente |
| T-010 | Base de tests | Tests | T-008, T-009 | | Configuracion de tests | pendiente |

## 4. Peticiones entre agentes

Ninguna por ahora.

## 5. Notas

- Frontend empieza en paralelo con Backend porque trabaja contra mocks generados desde el contrato.
- Tests escribe desde `docs/negocio/`, sin mirar la implementacion.
- Cada tarea que crea una capa añade sus jobs de CI pendientes (seccion 11 de `01-pipeline-desarrollo.md`).
