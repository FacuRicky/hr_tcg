# 01 - Pipeline de desarrollo

Estado: adaptado al proyecto en T-001 (clon de Hero Realms en Godot y C#). Base: plantilla v1.

## 1. Objetivo y principios

Definir como trabajan en paralelo los agentes, que toca cada uno, como se coordinan y que significa "hecho". El humano solo aprueba y mergea los PRs en GitHub.

Principios, tomados del modulo [Foundations of Agentic AI in GitHub](https://learn.microsoft.com/en-us/training/modules/foundations-agentic-ai/):

1. **La responsabilidad no se delega.** Los agentes proponen, el humano decide.
2. **Plan, accion, evaluacion en bucle.** Cada agente publica un plan antes de actuar y se evalua con señales objetivas (CI, tests, revision), no con su propia confianza.
3. **Permisos minimos.** Cada agente tiene solo las rutas y herramientas que necesita.
4. **Todo es trazable.** Objetivo, plan, cambios acotados, evidencia y decision humana quedan registrados.
5. **Un PR de agente se evalua como el de una persona.** Sin desconfianza por ser IA ni confianza por haber pasado el CI.

## 2. Stack acordado

| Capa | Tecnologia |
|---|---|
| Backend | C# sobre .NET 10 (`net10.0`), sin dependencias de Godot: motor de reglas, DTOs de mensajes, servidor de partida y simulador |
| Frontend | Godot 4.7.2 stable, edición .NET, con C#: cliente del juego y adaptador de red (ENet con DTLS) |
| Contrato | DTOs de mensajes entre cliente y servidor en `contract/`. Formato exacto abierto (DA-05 del ADR 001). |
| Tests | xUnit en `backend/` (versión exacta abierta, DA-04). Pruebas del cliente Godot en `frontend/tests/` (herramienta a fijar en la base de tests). |
| CI | GitHub Actions |
| Repositorio | <https://github.com/FacuRicky/hr_tcg> |

La arquitectura y sus reglas de aislamiento están en `docs/adr/001-stack-y-arquitectura.md`. El dominio está en `docs/negocio/`. Las decisiones finas se cierran en el documento de diseño y en los ADR. Las versiones se fijan exactas, nunca `latest`.

## 3. Agentes y modelos

El nivel de modelo se asigna segun el costo de equivocarse, no segun la cantidad de codigo.

| # | Agente | Responsabilidad | Escribe en | No toca | Nivel de modelo |
|---|---|---|---|---|---|
| 1 | **Negocio** | Dueño de requisitos, reglas de dominio y criterios de aceptacion. | `docs/negocio/` | Codigo | Alto |
| 2 | **Arquitecto** | Dueño del contrato, modelo de datos y ADRs. | `contract/`, `docs/adr/`, `docs/02-*` | Codigo de features | Alto |
| 3 | **Backend** | Implementa el servidor segun el contrato. | `backend/` | `frontend/`, `contract/` | Intermedio |
| 4 | **Frontend** | Implementa la UI segun el contrato. | `frontend/` | `backend/`, `contract/` | Intermedio |
| 5 | **Tests** | Escribe tests desde los criterios de aceptacion. | archivos de test, `e2e/` | Codigo de produccion | Intermedio |
| 6 | **Revisor** | Revisa cada rama antes del PR. Solo emite informe, no modifica nada. | nada (la sesion principal guarda `docs/reviews/`) | Todo | Alto |
| 7 | **Git** | Unico agente que hace commits, push y crea PRs. | Git, GitHub | Contenido de archivos | Ligero |

### Niveles de modelo

| Nivel | Familia de referencia | Cuando se usa |
|---|---|---|
| Alto | Claude Opus | Decisiones de negocio y diseño, y juicio sobre el trabajo de otros. Poco volumen, alto impacto. |
| Intermedio | Claude Sonnet | Implementacion a partir de especificaciones claras, con iteracion rapida. |
| Ligero | Claude Haiku | Tareas mecanicas con plantillas. |

Reglas:

- El Revisor usa un modelo de nivel igual o superior al de los agentes que revisa. Nunca inferior.
- Si un agente de nivel intermedio o ligero se atasca tras 2 intentos, no sube de modelo. Escala al Arquitecto (tecnico) o a Negocio (comportamiento).
- Los nombres exactos de modelo se fijan en `.kiro/agents/`, segun lo que ofrezca Kiro. Verificar los identificadores al crear el proyecto y revisarlos cada cierto tiempo por costo y calidad.

### Propiedad de archivos

- Un archivo tiene un solo agente dueño. Si otro necesita un cambio, lo pide por escrito (seccion 7).
- Solo el Arquitecto modifica el contrato.
- El agente de Tests no cambia codigo de produccion. Si encuentra un bug, lo reporta como hallazgo.

### Permisos de herramientas (minimos)

| Agente | Lee | Escribe | Ejecuta |
|---|---|---|---|
| Negocio | Todo | `docs/negocio/` | Nada |
| Arquitecto | Todo | `contract/`, `docs/adr/`, `docs/02-*` | Nada (el CI valida) |
| Backend | Todo | `backend/` | `dotnet` (format, build, test), simulador |
| Frontend | Todo | `frontend/` | `dotnet` (format, build), Godot en modo `--headless` |
| Tests | Todo | rutas de tests | runners de test |
| Revisor | Todo | nada | Nada |
| Git | Todo | Git y GitHub | `git`, `gh` |

Solo el agente Git usa `gh` y credenciales de GitHub. Ningun agente recibe secretos.

## 4. Estructura del repositorio

```text
/
├── backend/        # C# puro, sin Godot
│   ├── Rules/      # motor de reglas y datos de cartas (JSON)
│   ├── Protocol/   # DTOs de mensajes
│   ├── Server/     # servidor de partida (invitaciones, validación, vistas, resultado)
│   ├── Sim/        # simulador IA contra IA por consola
│   └── Tests/      # tests xUnit (dueño: agente Tests)
├── frontend/       # proyecto Godot 4.7.2 .NET: cliente y adaptador de servidor
│   └── tests/      # pruebas del cliente (dueño: agente Tests)
├── e2e/            # tests de punta a punta (dos clientes contra un anfitrión)
├── contract/       # mensajes entre cliente y servidor
├── docs/
│   ├── 01-pipeline-desarrollo.md
│   ├── 02-diseno-solucion.md
│   ├── 03-tareas.md
│   ├── negocio/    # reglas y criterios de aceptacion
│   ├── adr/        # decisiones de arquitectura
│   ├── planes/     # un plan por tarea y agente
│   └── reviews/    # informes del Revisor
├── scripts/ci/     # scripts usados por el pipeline
├── .github/
│   ├── workflows/ci.yml
│   └── pull_request_template.md
├── .kiro/
│   ├── agents/
│   ├── hooks/
│   └── steering/
├── global.json     # versión exacta del .NET SDK (sesión principal, DA-04)
├── .markdownlint-cli2.jsonc
└── .gitattributes
```

Archivos de test: en `backend/`, todo lo que está en `backend/Tests/` o en un proyecto `backend/<Nombre>.Tests/`. En `frontend/`, todo lo que está en `frontend/tests/`. Los patrones genéricos de la plantilla (`*_test.*`, `*.test.*`, `*.spec.*`, `tests/`, `testdata/`) siguen valiendo. Es la misma lista que usan `scripts/ci/check-pr.sh` y los permisos de `.kiro/agents/`.

Si un proyecto no tiene alguna capa, se borra la carpeta, su agente y su sufijo en `scripts/ci/check-pr.sh`.

## 5. Ciclo de cada agente: plan, accion, evaluacion

Cada agente repite este bucle en cada tarea.

1. **Plan.** Antes de tocar archivos escribe `docs/planes/<tarea>-<agente>.md` con:
   - Alcance: que archivos y comportamientos cambiara.
   - Criterios de exito: como se sabra que funciona.
   - Supuestos y decisiones abiertas.
   - Plan de vuelta atras: como se revierte.
2. **Accion.** Trabaja solo en su rama, dentro de sus rutas.
3. **Evaluacion.** Ejecuta lint, tests y validaciones. Si algo falla, corrige y vuelve a evaluar. Se basa en resultados de comandos, no en su impresion.
4. **Escalado.** Tras 2 intentos fallidos sobre el mismo problema, deja de iterar y lo escala (seccion 7).

## 6. Flujo por tarea

```text
Negocio ──► Arquitecto ──► Backend  ┐
(criterios)  (contrato)             ├─► Tests ──► Revisor ──► Git ──► Humano
                           Frontend ┘
```

1. **Negocio** escribe o actualiza los criterios de aceptacion (Dado/Cuando/Entonces).
2. **Arquitecto** actualiza el contrato y el modelo de datos si hace falta. Hasta que el contrato este listo, Backend y Frontend no empiezan.
3. **Backend, Frontend y Tests** trabajan en paralelo, cada uno con su plan:
   - Backend implementa contra el contrato.
   - Frontend usa mocks generados desde el contrato hasta que el backend este listo.
   - Tests escribe desde los criterios de aceptacion, sin mirar la implementacion.
4. **Revisor** revisa cada rama con la rubrica de la seccion 9. La sesion principal guarda su informe en `docs/reviews/<tarea>.md`.
5. Los agentes corrigen los bloqueantes y el Revisor confirma. **Maximo 2 rondas de revision por tarea:**
   - Ronda 1: revision inicial. Si el resultado es `cambios requeridos`, el agente dueño corrige los bloqueantes.
   - Ronda 2: el Revisor revisa solo las correcciones. Si quedan bloqueantes, la sesion principal se detiene y escala al humano con los dos informes. No hay ronda 3 sin decision humana.
   - Las sugerencias que no son bloqueantes no abren una ronda nueva: se anotan en el PR.
6. **Git** hace commits, push y abre el PR con la plantilla completa.
7. **El humano** revisa y mergea el PR en GitHub.

## 7. Coordinacion y trazabilidad

- Fuente de verdad del trabajo: `docs/03-tareas.md`. Cada tarea tiene ID, dueño, dependencias y estado (`pendiente`, `en curso`, `en revision`, `en PR`, `hecha`).
- Peticiones entre agentes: nota bajo la tarea con el formato `@agente: peticion`. Evita que dos agentes editen el mismo archivo.
- Conflictos de criterio: decide el Arquitecto en lo tecnico y Negocio en comportamiento. Si no se resuelve, se escala al humano.
- Cada agente registra supuestos y decisiones en su plan y en el PR, no solo el resultado.

**Traza minima de cada contribucion:**

| Elemento | Donde queda |
|---|---|
| Objetivo | Tarea en `03-tareas.md` y criterios en `docs/negocio/` |
| Plan | `docs/planes/` |
| Cambios acotados | Rama y commits |
| Evidencia automatica | Checks de GitHub Actions y reportes de tests |
| Juicio independiente | `docs/reviews/` |
| Decision humana | Merge manual del PR |
| Resultado | Merge, revert o escalado |

## 8. Ramas, commits y PRs

**Ramas:** `<tipo>/<id-tarea>-<resumen>`, por ejemplo `feat/T-012-filtro-por-fecha`. Un PR por rama. Cada agente productor termina el nombre de su rama con un sufijo, que el check `pr-rutas` usa para saber que rutas puede tocar:

| Sufijo | Agente | Rutas permitidas |
|---|---|---|
| `-backend` | Backend | `backend/**`, salvo archivos de test |
| `-frontend` | Frontend | `frontend/**`, salvo archivos de test |
| `-tests` | Tests | archivos de test de `backend/` y `frontend/`, `e2e/**` |
| `-contrato` | Arquitecto | `contract/**`, `docs/adr/**`, `docs/02-diseno-solucion.md`, `README.md` |
| `-negocio` | Negocio | `docs/negocio/**` |
| (sin sufijo) | Sesion principal | Sin chequeo de rutas: el check queda en aviso y lista los archivos. |

Todas las ramas pueden tocar ademas `docs/planes/**`, `docs/reviews/**` y `docs/03-tareas.md`.

**Archivos de gobierno:** `.github/**`, `scripts/ci/**`, `.kiro/**` y `AGENTS.md` definen las reglas del proceso. Ningun agente los modifica. Solo se cambian a pedido explicito del humano, desde la sesion principal de Kiro y en una rama sin sufijo de agente. Tres barreras lo aseguran:

1. Los agentes no tienen permiso de escritura sobre ellos (seccion 12).
2. El hook `guard-governance` de Kiro pide confirmacion al humano antes de cualquier escritura o comando que los toque (seccion 12).
3. `pr-rutas` falla si aparecen en un PR con sufijo de agente.

**Borrados:** un PR que borra archivos falla en `pr-borrados`, salvo que tenga la etiqueta `borrado-aprobado`. Solo la pone el humano; al agregarla el check se vuelve a ejecutar solo. La etiqueta se crea una vez en el repositorio.

**Commits:** Conventional Commits (`feat:`, `fix:`, `docs:`, `test:`, `chore:`, `refactor:`, `ci:`, `build:`, `perf:`). Mensaje en español, imperativo, con el ID de tarea en el cuerpo. Sin ñ ni tildes en mensajes de commit, nombres de ramas ni titulos de PR, para evitar problemas de codificacion en la terminal de Windows.

**Plantilla de PR** (`.github/pull_request_template.md`), obligatoria:

- Objetivo y tarea.
- Enlace al plan.
- Alcance: archivos cambiados y por que.
- Criterios de aceptacion cubiertos.
- Evidencia: checks, tests, enlace al informe del Revisor.
- Riesgos y plan de vuelta atras.
- Como probar.

**Reglas:**

- PRs pequeños: una tarea y una capa por PR.
- Orden de merge con dependencias: contrato, backend, frontend, tests/E2E.
- Etiquetas: `backend`, `frontend`, `tests`, `docs`, `borrado-aprobado`.

**Protecciones en GitHub** (las configura el humano, en Settings → Rules → Rulesets):

- Ruleset sobre `main`: requerir pull request, requerir que los checks pasen (los de `ci`), bloquear force push y borrado de la rama, requerir resolver las conversaciones.
- Sin reglas de aprobacion obligatorias si el humano es el unico mantenedor: su merge manual hace de aprobacion. Si el proyecto pasa a multiusuario, revisar esta decision y agregar `CODEOWNERS`.

**Restricciones del agente Git:**

- Nunca hace merge ni aprueba.
- Nunca hace force push ni reescribe historia compartida.
- No sube secretos. Revisa el diff antes del commit.
- No modifica la configuracion global de Git.

## 9. Rubrica del Revisor

El Revisor evalua cada rama como una contribucion de cualquier persona:

| Criterio | Pregunta |
|---|---|
| Intencion | ¿Hay objetivo claro y plan visible? |
| Alcance | ¿Los archivos cambiados coinciden con el plan? ¿Hay cambios extra sin justificar? |
| Evidencia | ¿Pasan los checks? ¿Los checks cubren el riesgo real? Un pipeline verde no basta. |
| Contrato | ¿La implementacion coincide con el contrato? |
| Negocio | ¿Cumple los criterios de aceptacion y las reglas de dominio? |
| Seguridad | ¿Validacion de entrada, secretos, consultas parametrizadas? |
| Aislamiento | ¿Se cumplen las 6 reglas del ADR 001 (sección 3.3)? 1) `backend/` sin Godot y motor determinista (sin azar sin semilla ni reloj en `backend/Rules/`); 2) servidor autoritativo, ninguna regla calculada en el cliente; 3) mensajes como DTOs; 4) RPC solo dentro de la implementación de red; 5) estado serializable; 6) sin `MultiplayerSynchronizer` ni `MultiplayerSpawner`. ¿La vista de cada jugador oculta la mano rival, el orden de los mazos y la semilla? |
| Propiedad | ¿Cada agente toco solo sus rutas? |
| Archivos sensibles | ¿El diff toca `.github/**`, `scripts/ci/**`, `.kiro/**`, `AGENTS.md`, `.gitattributes`, `.markdownlint-cli2.jsonc` o este documento? Si es asi, ¿se quito, desactivo o debilito algun job `pr-*` o `security-secretos` respecto de `main`? |
| Borrados | ¿El PR borra archivos? ¿Cada borrado esta justificado en el plan? |
| Vuelta atras | ¿Es claro como revertir? |

Resultado: `aprobado`, `cambios requeridos` (con bloqueantes) o `escalar a humano`.

Si el PR toca archivos sensibles o borra archivos, el informe empieza con un bloque **"Requiere revision humana"**. El Revisor hace esta comprobacion leyendo el diff, sin depender del pipeline del PR.

## 10. Definicion de "hecho"

- [ ] Cumple todos los criterios de aceptacion.
- [ ] Hay plan publicado y se corresponde con lo entregado.
- [ ] El contrato coincide con la implementacion.
- [ ] Tests unitarios y de integracion pasan, y los criterios clave tienen test.
- [ ] Lint y formato limpios.
- [ ] El informe del Revisor no tiene bloqueantes abiertos.
- [ ] Si la tarea crea una capa nueva, añade sus jobs pendientes de CI (seccion 11).
- [ ] Los checks de GitHub Actions estan en verde.
- [ ] El PR tiene la plantilla completa.
- [ ] El humano aprobo y mergeo el PR.

## 11. CI en GitHub Actions

El workflow `.github/workflows/ci.yml` corre en cada PR y en `main`.

**Jobs activos desde el inicio:**

| Job | Que verifica | Cuando corre |
|---|---|---|
| `pr-convenciones` | Nombre de rama, titulo del PR y mensajes de commit segun la seccion 8. | Solo en PRs |
| `pr-rutas` | Que cada agente toque solo sus rutas, segun el sufijo de la rama. Falla si hay archivos fuera de ruta. Aviso si la rama no tiene sufijo. | Solo en PRs |
| `pr-borrados` | Que no se borren archivos sin la etiqueta `borrado-aprobado`. | Solo en PRs |
| `pr-archivos-sensibles` | Aviso si el PR modifica archivos de gobierno o sensibles. | Solo en PRs |
| `docs-markdown` | Formato de los documentos en `docs/` con markdownlint. | Siempre |
| `security-secretos` | Que no haya secretos en el historial (gitleaks). Publica el informe como artefacto. | Siempre |

**Avisos:** los scripts de `scripts/ci/` terminan con codigo 3 cuando hay algo que revisar pero no bloquear. El workflow lo convierte en una anotacion amarilla y el job termina en verde. Una anotacion significa: revisa a mano lo que lista antes de mergear.

**Seguridad del workflow:**

- `permissions: contents: read` por defecto.
- El titulo del PR y el nombre de la rama son datos no confiables: se pasan por `env`, nunca dentro de `${{ }}` en `run`.
- Fijar cada accion por SHA de commit antes de usar la plantilla en serio, y revisar las versiones de las imagenes.

**Limite conocido:** en un PR, GitHub ejecuta el workflow de la rama del PR. Un PR que quita o debilita estos jobs tambien quita su aviso. Por eso el Revisor comprueba esos cambios de forma independiente (seccion 9) y el humano revisa linea por linea cualquier cambio en `.github/` y `scripts/ci/`. Para endurecerlo, el ruleset de `main` puede exigir que los checks por nombre pasen.

**Pruebas locales de los controles:** `scripts/ci/check-pr.sh` acepta la variable `CHANGES_FILE` con la salida de `git diff --name-status -M`, para probarlo sin GitHub.

**Jobs pendientes, que se añaden con cada capa:**

No se incluyen todavia porque no hay codigo que verificar, y un job que nunca corrio puede estar roto sin que nadie lo note. Como `.github/` es un archivo de gobierno, los agentes no añaden sus jobs. El flujo es:

1. El agente de la capa escribe en su plan los comandos exactos que necesita el job, probados en local, y deja la peticion `@humano: añadir job <nombre>` en su plan y en su respuesta final.
2. El humano le pide el cambio a la sesion principal de Kiro, que lo hace en una rama sin sufijo y abre el PR.
3. El PR de la capa y el del job se mergean juntos. La tarea no esta hecha hasta que su job corre en verde.

| Job | Se añade con | Comandos los define |
|---|---|---|
| `backend-lint`, `backend-build` | Primer codigo en `backend/` | Backend |
| `backend-test` | Primeros tests en `backend/` | Tests |
| `frontend-lint`, `frontend-build` | Primer codigo en `frontend/` | Frontend |
| `frontend-test` | Primeros tests en `frontend/` | Tests |
| `e2e` | Primer flujo completo de punta a punta | Tests |
| `contract-lint` | Primer contrato | Arquitecto |

Reglas para estos jobs: usan `paths` o un chequeo de existencia sobre su carpeta, fijan la version de cada imagen y herramienta (nada de `latest`), y se mueven a la tabla de jobs activos al añadirse.

Comandos de referencia para este stack (cada agente confirma los exactos, probados en local, en su plan):

| Job | Comando de referencia | Notas |
|---|---|---|
| `backend-lint` | `dotnet format backend/<solucion>.sln --verify-no-changes` | Más el chequeo de aislamiento del ADR 001, sección 5: sin `using Godot`, `GodotSharp` ni `Godot.NET.Sdk` en `backend/`; sin `new Random()` sin semilla, `Random.Shared`, `Guid.NewGuid`, `DateTime.Now`, `DateTime.UtcNow` ni `Environment.TickCount` en `backend/Rules/`. |
| `backend-build` | `dotnet build backend/<solucion>.sln -c Release` | No necesita Godot: si compila sin Godot instalado, `backend/` no depende de él. |
| `backend-test` | `dotnet test backend/<solucion>.sln -c Release --logger trx` | |
| `frontend-lint` | `dotnet format frontend/<proyecto>.sln --verify-no-changes` | Más el chequeo de RPC fuera de la capa de red y de `MultiplayerSynchronizer`/`MultiplayerSpawner`. |
| `frontend-build` | Compilar con `dotnet build` y exportar con Godot 4.7.2 .NET en modo `--headless` | El runner necesita Godot 4.7.2 .NET con versión fija. |
| `frontend-test` | Lo define Tests al elegir la herramienta de pruebas de Godot | |

**Herramientas locales:** Godot 4.7.2 stable .NET y el .NET SDK 10 fijado en `global.json`. En PowerShell, `dotnet` funciona sin alias; `npx.cmd` solo hace falta para el linter de documentos.

**Correr el linter de documentos en local:** `npx.cmd --yes markdownlint-cli2@0.24.2 "docs/**/*.md"`.

## 12. Como se ejecutan los agentes en Kiro

- Cada agente se define en `.kiro/agents/<agente>.md` (frontmatter YAML y prompt en el cuerpo), con su modelo, sus rutas de escritura y sus herramientas.
- Una sesion orquestadora lee `03-tareas.md` y lanza en paralelo los agentes de la etapa que corresponda.
- Reglas de trabajo aprendidas: `AGENTS.md` (fuente unica). `.kiro/steering/reglas-de-trabajo.md` lo incluye para Kiro y `.github/copilot-instructions.md` remite a el para Copilot.

| Agente | Modelo | Herramientas | Escribe en |
|---|---|---|---|
| `negocio` | `claude-opus-5.5` | lectura, escritura | `docs/negocio/**`, `docs/planes/**` |
| `arquitecto` | `claude-opus-5.5` | lectura, escritura | `contract/**`, `docs/adr/**`, `docs/02-diseno-solucion.md`, `README.md`, `docs/planes/**` |
| `backend` | `claude-sonnet-5.5` | lectura, escritura, terminal | `backend/**` salvo tests, `docs/planes/**` |
| `frontend` | `claude-sonnet-5.5` | lectura, escritura, terminal | `frontend/**` salvo tests, `docs/planes/**` |
| `tests` | `claude-sonnet-5.5` | lectura, escritura, terminal | archivos de test, `e2e/**`, `docs/planes/**` |
| `revisor` | `claude-opus-5.5` | solo lectura | nada |
| `git` | `claude-haiku-5.5` | lectura, terminal | nada (solo Git y GitHub) |

- Ningun agente tiene la herramienta de borrar archivos ni acceso a la red.
- Las rutas se limitan con una regla `allow` sobre las rutas propias y una regla `deny` sobre `**` con esas rutas excluidas.
- Ningun agente puede escribir archivos de gobierno: tienen una regla `deny` explicita, y los agentes con terminal tienen bloqueados los comandos que los mencionan.
- Los agentes con terminal tienen reglas `deny` para borrados, Git destructivo, `--no-verify`, `gh`, `curl` e `Invoke-WebRequest`. El agente `git` si usa `gh`, pero tiene bloqueados merge, aprobar, cerrar, editar, `gh api`, etiquetas, force push y reescritura de historia.
- Para cambiar de modelo se edita el campo `model` del agente. El identificador debe coincidir con los que muestra el selector de modelos de Kiro.

**Permisos del humano:** `C:\Users\<usuario>\.kiro\settings\permissions.yaml` (fuera del repo, ver `docs/permissions.ejemplo.yaml`). Kiro comprueba cada accion de un agente contra sus propios permisos y contra los de la sesion principal, y gana el mas estricto. Las escrituras en archivos de gobierno no estan permitidas ahi, asi que siguen pidiendo confirmacion.

**Verificacion de commits y PRs:** si la terminal de Kiro en Windows es inestable, la sesion principal no lanza comandos para comprobar el resultado de un commit, push o `gh pr create`. Avisa al humano, que lo revisa en GitHub.

**Limite conocido:** las reglas de terminal comparan patrones de texto. Frenan errores y comandos habituales, pero un comando escrito de otra forma podria pasar. Los jobs `pr-*` del CI son la segunda barrera.

## 13. Riesgos y mitigaciones

| Riesgo | Mitigacion |
|---|---|
| Backend y Frontend divergen | Contrato fijado primero y validado en CI. |
| Agente ejecuta sin plan | Plan obligatorio en `docs/planes/` y en la plantilla del PR. |
| Permisos de mas | Rutas y herramientas minimas por agente; solo Git usa `gh`. |
| Razonamiento oculto | Supuestos y decisiones registrados en plan y PR. |
| Confianza ciega en el CI | Rubrica del Revisor y aprobacion humana. |
| Tests que solo confirman la implementacion | Tests escritos desde criterios, sin ver el codigo. |
| Conflictos de merge | Propiedad exclusiva de rutas y ramas, verificada por `pr-rutas`. |
| Un agente escribe fuera de su ruta usando la terminal | `pr-rutas` falla en el PR aunque el archivo se haya escrito por terminal. |
| Un agente borra archivos | `pr-borrados` exige la etiqueta `borrado-aprobado`. Lo que tiene commit se recupera con Git. |
| Un agente desactiva los chequeos editando el CI | Los agentes no pueden escribir archivos de gobierno, el hook `guard-governance` pide confirmacion y `pr-rutas` falla si llegan desde una rama de agente. Ademas, `pr-archivos-sensibles` avisa, el Revisor compara los jobs con `main` y el humano revisa el cambio linea por linea. |
| Errores sutiles del modelo ligero o intermedio | Revisor con modelo de nivel alto. |
| Alcance que crece | Negocio mantiene el MVP; lo demas va a un backlog. |
| Bucles infinitos de correccion | Escalado tras 2 intentos fallidos por agente y maximo 2 rondas de revision por tarea (seccion 6). |
| Agentes que lanzan agentes sin fin | Ningun agente tiene la herramienta de subagentes: solo la sesion principal los lanza. |
| Un agente se interrumpe a mitad de una tarea de Git | Comprobar el estado real (`git log`, `.git/refs`, `gh pr list`) antes de relanzar, para no duplicar commits ni PRs. |
| Terminal de Kiro inestable en Windows | Salidas a `.tmp/`, comandos pequeños, no reintentar en bucle; el humano corre en su terminal lo que se cuelgue. |
