# T-001 - Adaptar la plantilla al proyecto (sesión principal)

Rama: `chore/T-001-adaptar-plantilla` (sin sufijo: la sesión principal toca archivos de gobierno a pedido explícito del humano).

## Alcance

Adaptar la plantilla al stack del ADR 001 (Godot 4.7.2 .NET, C#, .NET 10, servidor autoritativo con el anfitrión como servidor).

| Archivo | Cambio |
|---|---|
| `docs/01-pipeline-desarrollo.md` | Sección 2 (stack y repositorio), sección 4 (estructura), sección 9 (fila Aislamiento en la rúbrica), sección 11 (comandos de los jobs pendientes). |
| `.kiro/agents/backend.md` | Reglas técnicas de C# y .NET, comandos, patrones de archivos de test de C#. |
| `.kiro/agents/frontend.md` | Reglas técnicas de Godot y C#, comandos. Quitar las reglas de npm. |
| `.kiro/agents/tests.md` | Herramientas de test (xUnit en `backend/`, pruebas de Godot en `frontend/`), patrones de archivos de test. |
| `.kiro/agents/revisor.md` | Revisar las reglas de aislamiento del ADR 001. |
| `scripts/ci/check-pr.sh` | `is_test_file`: aceptar `backend/Tests/`, `backend/*.Tests/` y `frontend/tests/`. |
| `.gitignore` | Ignorar `.godot/`, `bin/`, `obj/`, `.vs/`, `*.user`, `TestResults/`. |
| `docs/03-tareas.md` | Ordenar la oleada 0 según el trabajo hecho (T-001 plantilla, T-002 ADR). |

Entran en el mismo PR los documentos ya escritos en esta sesión: `docs/negocio/hero-realms-referencia.md`, `docs/negocio/hero-realms-digital-vs-fisico.md`, `docs/adr/001-stack-y-arquitectura.md`, `docs/planes/T-002-arquitecto.md`.

Fuera de alcance: `.github/workflows/ci.yml` (los jobs de backend y frontend se añaden cuando exista código, sección 11 del pipeline), `global.json` (se crea al instalar el SDK, DA-04), `docs/02-diseno-solucion.md`.

## Criterios de éxito

- No quedan campos `<completar>` en la sección 2 del pipeline.
- Las reglas técnicas de backend, frontend y tests nombran C#, .NET 10, Godot 4.7.2 .NET y las reglas de aislamiento del ADR 001.
- `check-pr.sh` clasifica como test `backend/Tests/RulesTests.cs` y `frontend/tests/CardViewTest.cs`, y no clasifica como test `backend/Rules/Card.cs`. Se prueba con `CHANGES_FILE`.
- Los patrones de test de `check-pr.sh`, `backend.md`, `frontend.md` y `tests.md` coinciden.
- markdownlint de `docs/` sin errores.

## Supuestos

- El proyecto de tests de C# se llama `backend/Tests/` (ADR 001, sección 3.4). Se acepta también `backend/<Nombre>.Tests/` por convención de .NET.
- Las pruebas del cliente Godot viven en `frontend/tests/`. La herramienta concreta (por ejemplo GdUnit4) se fija en T-010 con versión exacta.
- Los identificadores de modelo de `.kiro/agents/` (`claude-opus-5.5`, `claude-sonnet-5.5`, `claude-haiku-5.5`) no se pueden verificar desde la terminal: lo confirma el humano en el selector de modelos de Kiro.

## Vuelta atrás

Todo el cambio es un PR. Se revierte con `git revert` del commit de merge. No hay migraciones ni borrados.
