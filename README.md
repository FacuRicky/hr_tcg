# Plantilla Kiro

Plantilla para empezar un proyecto con una metodologia de trabajo con agentes: siete agentes de Kiro con permisos minimos, un plan por tarea, un Revisor independiente, un PR por tarea y controles de alcance en el CI. El humano solo revisa y mergea los PRs en GitHub.

Sale de ke-como, una app de recetas en Go y React que se construyo con este metodo. Esta version no depende de ningun stack y usa GitHub (Actions, `gh`, pull requests).

## Contenido

| Ruta | Para que sirve |
|---|---|
| `BOOTSTRAP.md` | Prompt para pegar en un chat nuevo de Kiro y arrancar el proyecto. |
| `.kiro/agents/` | Los 7 agentes: negocio, arquitecto, backend, frontend, tests, revisor y git. |
| `AGENTS.md` | Reglas de trabajo aprendidas. Estandar abierto: lo leen Kiro, Copilot, Codex, Cursor y otras. Fuente unica. |
| `.kiro/steering/reglas-de-trabajo.md` | Incluye `AGENTS.md` para que Kiro lo cargue en cada sesion. |
| `.github/copilot-instructions.md` | Remite a `AGENTS.md` para GitHub Copilot. |
| `.kiro/hooks/` | Hook `guard-governance`: pide confirmacion antes de tocar `.github/`, `scripts/ci/` o `.kiro/`. |
| `.github/workflows/ci.yml` | Checks de convenciones, rutas por agente, borrados, archivos sensibles, markdown y secretos. |
| `.github/pull_request_template.md` | Plantilla de PR. |
| `scripts/ci/` | Scripts de los checks. Se pueden probar en local con `CHANGES_FILE`. |
| `docs/01-pipeline-desarrollo.md` | La metodologia completa. |
| `docs/02-diseno-solucion.md`, `docs/03-tareas.md` | Esqueletos para completar. |
| `docs/permissions.ejemplo.yaml` | Ejemplo de `permissions.yaml` (archivo personal, no se aplica solo). |

## Como se usa

1. En GitHub: abrir esta plantilla (repositorio marcado como *Template repository*) y elegir **Use this template**. Crear el repositorio nuevo, privado.
2. Clonarlo y abrir la carpeta en Kiro.
3. Autenticar `gh` una vez: `gh auth login`.
4. Abrir un chat nuevo y pegar el prompt de `BOOTSTRAP.md`, completando los datos del proyecto.
5. En GitHub, configurar el ruleset de `main` y crear la etiqueta `borrado-aprobado` (seccion 8 del pipeline).
6. Opcional: copiar lo que corresponda de `docs/permissions.ejemplo.yaml` a `C:\Users\<usuario>\.kiro\settings\permissions.yaml`.

## Que hay que adaptar en cada proyecto

- **Stack:** las secciones "Reglas tecnicas" de `backend.md`, `frontend.md` y `tests.md`, y la seccion 2 del pipeline. Si no hay frontend, borrar su agente, su sufijo en `scripts/ci/check-pr.sh` y sus filas en el pipeline.
- **Rutas:** `backend/`, `frontend/`, `e2e/` y `contract/` son los nombres por defecto. Si se cambian, actualizar `check-pr.sh` (funciones `owner`, `is_test_file`, `allowed`), los agentes y la seccion 4 del pipeline.
- **Modelos:** los identificadores de `.kiro/agents/*.md` (`claude-opus-5.5`, `claude-sonnet-5.5`, `claude-haiku-5.5`) deben coincidir con los que ofrezca Kiro. Verificarlos.
- **Acciones de CI:** fijar cada accion de `ci.yml` por SHA de commit.

## Mantenimiento de la plantilla

Cada regla nueva que se aprenda en un proyecto se agrega aqui, en `AGENTS.md` o en el pipeline.

## Uso con otras herramientas de IA

La metodologia (`docs/`), el CI y las reglas de `AGENTS.md` sirven para cualquier asistente. Lo propio de Kiro son `.kiro/agents/` (agentes con permisos por ruta), el hook `guard-governance` y `permissions.yaml`. Con Copilot u otra herramienta no hay permisos por ruta: la barrera son los checks `pr-*` del CI. Si se usan agentes personalizados de Copilot (`.github/agents/*.agent.md`), se crean a partir de los de `.kiro/agents/`. Los proyectos ya creados no se actualizan solos: se copian a mano los cambios que interesen.

No guardar en este repositorio secretos, rutas personales ni datos de ningun proyecto.
