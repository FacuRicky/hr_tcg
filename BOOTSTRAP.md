# Bootstrap: prompt para un chat nuevo

Pegar este texto en un chat nuevo de Kiro, con la carpeta del proyecto abierta, despues de completar los campos entre `<...>`.

---

Vamos a empezar un proyecto nuevo con la metodologia de trabajo de este repositorio. Lee primero, en este orden: `README.md`, `AGENTS.md`, `docs/01-pipeline-desarrollo.md`, `docs/03-tareas.md` y los agentes de `.kiro/agents/`. Responde siempre en español.

**El proyecto**

- Nombre: `<nombre>`
- Que es y para quien: `<descripcion en 2 o 3 lineas>`
- Alcance del MVP (lo que si): `<lista>`
- Fuera del MVP (lo que no): `<lista>`
- Stack que prefiero (o "propon opciones"): `<backend, frontend, base de datos, o "sin frontend">`
- Repositorio: `<url de GitHub>`

**Que quiero que hagas, en este orden, sin saltarte pasos**

1. Confirmar que entendiste la metodologia en pocas lineas y preguntarme lo que falte del proyecto. Si el stack no esta decidido, comparar opciones y recomendar una.
2. Adaptar la plantilla al proyecto, en una rama sin sufijo (`chore/T-001-adaptar-plantilla`):
   - Completar la seccion 2 y los campos `<...>` de `docs/01-pipeline-desarrollo.md`.
   - Completar las secciones "Reglas tecnicas" de `backend.md`, `frontend.md` y `tests.md`. Si no hay frontend, quitar su agente y su sufijo.
   - Ajustar rutas en `scripts/ci/check-pr.sh` si cambia la estructura.
   - Verificar los identificadores de modelo de los agentes contra los que ofrece Kiro.
3. Escribir `docs/02-diseno-solucion.md` conmigo: vision, requisitos RF, reglas DR, casos limite, arquitectura, modelo de datos, API y decisiones. Marcar como decision abierta todo lo que yo deba decidir.
4. Escribir `docs/03-tareas.md` con las oleadas del proyecto, tareas con dueño y dependencias.
5. Despues, ir tarea por tarea con los agentes: plan, accion, Revisor (maximo 2 rondas), agente Git y PR.

**Reglas para esta sesion**

- No hagas commits, push ni PRs sin avisarme. Los archivos de gobierno (`.github/`, `scripts/ci/`, `.kiro/`) solo se tocan si te lo pido.
- Si la terminal se cuelga, no reintentes en bucle: escribe la salida a `.tmp/`, o dime que comando correr.
- Antes de lanzar al agente Git, comprueba que `gh` este autenticado (`gh auth status`) y que lo que le pides este permitido por su configuracion.
- Si un agente se interrumpe, mira el estado real (`git log`, `.git/refs`, `gh pr list`) antes de relanzarlo.
- Al terminar cada paso, dime que quedo hecho, que falta y que decision necesitas de mi.

---

## Antes de pegar el prompt (una sola vez por proyecto)

- [ ] Repositorio creado desde la plantilla y clonado.
- [ ] `gh auth login` hecho y `gh auth status` en verde.
- [ ] Etiqueta `borrado-aprobado` creada en el repositorio.
- [ ] Ruleset de `main` configurado (seccion 8 del pipeline).
- [ ] `permissions.yaml` revisado (`docs/permissions.ejemplo.yaml`).
