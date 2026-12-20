# AGENTS.md

Instrucciones para cualquier asistente de IA que trabaje en este repositorio (Kiro, GitHub Copilot, Codex, Cursor u otros). Es la fuente unica de las reglas de trabajo. `.kiro/steering/` y `.github/copilot-instructions.md` solo remiten a este archivo.

El proceso completo esta en `docs/01-pipeline-desarrollo.md`. El trabajo pendiente, en `docs/03-tareas.md`.

## Idioma y formato

- Responder siempre en español.
- Sin ñ ni tildes en nombres de ramas, mensajes de commit y titulos de PR (problemas de codificacion en la terminal de Windows). En documentos y codigo si se usan.
- Commits con Conventional Commits (`feat`, `fix`, `docs`, `test`, `chore`, `refactor`, `ci`, `build`, `perf`), en español, imperativo, asunto de 72 caracteres o menos, con el ID de tarea en el cuerpo.
- Ramas: `<tipo>/T-NNN-resumen[-sufijo]`. El sufijo (`-backend`, `-frontend`, `-tests`, `-contrato`, `-negocio`) lo usa el check `pr-rutas`. Las ramas de la sesion principal no llevan sufijo.

## Proceso

- Antes de cualquier tarea de codigo: plan en `docs/planes/<tarea>-<agente>.md` (alcance, criterios de exito, supuestos, vuelta atras). Evidencia por comandos ejecutados, no por impresion.
- Cada agente escribe solo en sus rutas (seccion 3 del pipeline). Un archivo tiene un solo dueño; los cambios en archivos ajenos se piden por escrito (`@agente: peticion`).
- Cada tarea que crea una capa deja en su plan los comandos de sus jobs de CI y termina con `@humano: añadir job <nombre>`.
- Un test que falla por un bug real se reporta, no se ajusta para que pase.
- Ahorro: cada comando de comprobacion cuesta creditos; no reintentar comprobaciones.

## Git y GitHub

- Comandos de Git en orden, nunca en paralelo: `add`, despues `commit`, despues `push`. En paralelo pueden ejecutarse desordenados y dejar un commit incompleto.
- `git add` siempre por nombre de archivo. Nunca `git add -A` ni `git add .`. Un PR, una tarea, una capa.
- `main` esta protegida: sin push directo, merge solo por PR con checks en verde. El merge lo hace siempre el humano.
- Nunca `git stash`, `git reset`, `git clean`, force push ni borrar archivos sin que el humano lo pida.
- Antes de crear ramas nuevas: `git fetch origin`. Si se cuelga (suele ser un login pendiente en el navegador), cortarlo y pedir al humano que lo corra.
- Una rama atrasada se actualiza con `git merge --ff-only origin/main`. El agente Git no usa `rebase`.
- Despues de commit, push o `gh pr create`, no verificar por terminal si la terminal es inestable. Avisar al humano y que lo revise en GitHub.
- Autenticar `gh` una sola vez antes de usar el agente Git: `gh auth login`. Un login pendiente en el navegador deja colgados a los agentes.
- Si un agente se interrumpe a mitad de una tarea de Git, comprobar el estado real (`git log`, `.git/refs` o `.git/packed-refs`, `gh pr list`) antes de relanzarlo, para no duplicar commits ni PRs.

## Terminal en Windows (PowerShell)

- En PowerShell usar `npm.cmd` y `npx.cmd` (la politica de ejecucion bloquea `npm.ps1`). Sin `cmd /c "..."`.
- PowerShell 5.1 corta los argumentos con comillas dobles internas al pasarlos a programas como `gh`, `glab` o `git`. Una descripcion de PR con `"texto"` dentro falla con un error confuso (por ejemplo `unknown command "de"`) y no crea nada. En titulos y descripciones de PR y commits: sin comillas dobles internas. La descripcion va en un here-string de comillas simples (`@' ... '@`) y el titulo entre comillas simples.
- Salidas temporales en `.tmp/` dentro del proyecto (ignorada por Git). Leer fuera del workspace puede pedir aprobacion.
- La terminal integrada del asistente puede devolver salidas cortadas, repetidas o ninguna. Para leer una salida completa: escribirla a un archivo (`comando *> .tmp/salida.txt`) y leerla con la herramienta de lectura.
- Si un comando tarda, esperar y volver a leer antes de reintentar. Si la terminal deja de responder, cortar el proceso y pedir al humano que corra el comando en su terminal. No reintentar en bucle.

## Agentes

- Darles tareas chicas y la orden de cortar si un paso no termina: pueden quedarse esperando un comando colgado hasta el limite de tiempo.
- Un agente que se atasca tras 2 intentos escala (tecnico: Arquitecto; comportamiento: Negocio). No sube de modelo.
- Revision: un Revisor por tarea, maximo 2 rondas, sin relanzarlo por detalles. El Revisor no escribe: la sesion principal guarda su informe en `docs/reviews/<tarea>.md`. Las sugerencias que no son bloqueantes no abren ronda nueva.
- Antes de lanzar al agente Git, revisar que lo que se le pide este permitido por su configuracion (no tiene `rebase`, `reset`, `--amend` ni merge).

## Archivos de gobierno

- `.github/`, `scripts/ci/`, `.kiro/` y este archivo definen las reglas del proceso. Solo se cambian a pedido explicito del humano, desde la sesion principal y en una rama sin sufijo de agente.
- El check `pr-archivos-sensibles` avisa si un PR los toca, y `pr-rutas` falla si llegan desde una rama de agente.

## Aprobaciones

- Antes de un comando o escritura que pida aprobacion, explicar en una linea que hace.

## Especifico de cada herramienta

- **Kiro:** agentes en `.kiro/agents/` (modelo, herramientas y rutas por agente), hook `guard-governance` en `.kiro/hooks/` (pide confirmacion antes de tocar archivos de gobierno) y permisos del humano en `C:\Users\<usuario>\.kiro\settings\permissions.yaml` (ejemplo en `docs/permissions.ejemplo.yaml`). Para leer una salida larga, tambien sirve lanzar el comando con `control_pwsh_process` y leerlo con `get_process_output`. `git push` y `gh pr create` piden confirmacion salvo que el humano los permita en su `permissions.yaml`.
- **GitHub Copilot y otras:** no aplican los permisos por ruta ni el hook de Kiro. Respetar igual las rutas de cada agente de la seccion 3 del pipeline; los checks `pr-*` del CI son la barrera que funciona con cualquier herramienta.
