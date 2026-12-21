# Plan T-007 - Arquitecto: diseño v2, ADR 002 y contrato v1

Rama: `docs/T-007-contrato-v1-contrato`. La tarea se hace en dos partes.

## Alcance

### Parte 1 (entregada, sin commit)

- `docs/02-diseno-solucion.md` pasa a v2 con todas las decisiones del humano de T-005: H-1 a H-13, I-1 a I-5 y las propuestas P-NN aprobadas (P-10 invertida, P-02 y P-19 retiradas). Incluye:
  - RF-22 y RF-24 reescritos; RF nuevos para "Jugar todas" (H-2, P-16, P-17), la marca "orden importa" (H-13, I-4) y la mano visible durante el turno del rival (H-6); RF-21 ampliado con contadores y resaltado (H-9, H-10).
  - Reglas nuevas: comienzo del turno (P-04, P-05, cierra DO-04), turnos estrictos (H-1), orden de resolución (P-01), elección pendiente (P-03), recálculo de cuentas (I-1, P-20), no atacar con cartas en la mano (H-11).
  - DR-16, DR-21, DR-35, DR-50, RF-05b, RF-06, RF-08, RF-09 y RF-42 completados con P-07, P-08, P-09, H-12 y P-10, P-13, P-18, P-06 y P-17, P-14, y P-11, P-12 y P-15.
  - CL-16 y CL-18 corregidos, RF-27b aclarado, nombres de facciones en español.
  - Marca "orden importa" y cartas de prueba en el modelo de datos (sección 7); "Jugar todas" en las jugadas y los mensajes (secciones 7 y 8).
  - Una D-NN por decisión nueva en la sección 10.1; DO-04 y DO-12 cerradas; decisiones abiertas nuevas donde algo no cuadra.
- `docs/adr/002-sincronizacion-partida-libre.md` (nuevo): resuelve DO-12.
- `docs/adr/001-stack-y-arquitectura.md`: enmienda (opción C para la partida libre, DA-09, DA-10, ubicación de la IA básica, nombres de facciones) y estado.
- Este plan.

### Parte 2 (esta entrega)

Decisiones del humano sobre las abiertas de la parte 1, que se registran sin reabrirlas:

| Decisión del humano | Dónde queda |
|---|---|
| ADR 002 aprobado | ADR 002 en estado aceptado; D-55. |
| DO-13: deshacer después de "Jugar todas" de a una carta | RF-28, D-56; evento `cardPlayed.viaPlayAll`. |
| DO-14: la copia más nueva pisa a la otra, sin bloqueo; la huella sigue detectando y avisando | ADR 002, sección 3.6; CL-29, D-57; mensajes `p2p.syncState` y `p2p.syncAck`, evento `copiesDiverged`. |
| DO-15: la rendición no entregada antes de las 48 horas cuenta | ADR 002, sección 3.5; RF-06, CL-30, D-58; mensaje `p2p.surrender`. |
| DA2-02: cada partida libre guarda sus datos de cartas | ADR 002, sección 3.1; RF-09b, D-59. |
| DA2-01 y DA-11: el anfitrión escribe la dirección; el invitado la puede editar en la partida libre | ADR 001, sección 3.6; ADR 002, sección 3.5; D-60; `invitation.schema.json`. |
| DA-07: los JSON de cartas los edita Backend; carpeta de equilibrio a futuro | ADR 001, DA-07 y DF-07; D-61. |
| `rollForward: latestPatch` como excepción aceptada | ADR 001, sección 3.1 y DA-04; D-62. |
| Firma de los turnos descartada para el MVP | ADR 001, DF-06; ADR 002, sección 3.9; D-63. |

Archivos:

- `contract/README.md`: formato y motivos, sobre, operaciones, errores, invitación, secretos, reglas de filtrado, flujos, datos de cartas, huellas, validación y versionado.
- `contract/schemas/`: `common`, `config`, `cards`, `events`, `view`, `public-projection`, `result`, `invitation`, `c2s`, `s2c`, `p2p` y `message` (`*.schema.json`).
- `contract/examples/`: un ejemplo por mensaje principal (`messages/`), cartas del set base y de prueba (`cards/`), configuración, invitación y resultado.
- `docs/adr/001-stack-y-arquitectura.md`, `docs/adr/002-sincronizacion-partida-libre.md`, `docs/02-diseno-solucion.md` y este plan.

### Ronda 1 de revisión (correcciones)

- Bloqueante D-67: pisar una copia ya no mueve cartas entre la mano y el mazo del que pierde. Lo público común lo decide la copia ganadora; la mano y el mazo, su dueño. Algoritmo paso a paso en `contract/README.md`, sección 10.5; alineados ADR 002 (secciones 3.4 y 3.6), CL-29 y D-67. `p2p.syncAck` agrega `corrections` (`syncCorrection`) y `copiesDiverged` agrega `ownerCorrections` y `unresolved`.
- Huella: momento fijo (final del turno, fase `betweenTurns`) en la proyección, el README (sección 12) y el ADR 002. Error nuevo `previous-hash-mismatch` y orden de comprobaciones de `p2p.turnAck`.
- `choice.purpose` (lista cerrada), descripción de `validActions`, respuestas de `c2s.action`, `correlationId` en `s2c.joinRejected` y `p2p.joinRejected`, jugadas de la sección 7 del diseño y ejemplos negativos en `contract/examples/invalid/`.

## Criterios de éxito

- Cada H-N, I-N y P-NN aprobada aparece en un RF, DR o CL del diseño y tiene una D-NN en la sección 10.1. P-02 y P-19 constan como retiradas; P-10, como invertida.
- Las 15 peticiones `@arquitecto` de `docs/negocio/criterios/trazabilidad.md` (sección 6) y las de `docs/03-tareas.md` (sección 4, revisión de T-003) quedan atendidas o, si no cuadran, como decisión abierta con dueño.
- El ADR 002 tiene contexto, opciones, decisión, consecuencias y decisiones abiertas, y no contradice D-21, D-27 ni RF-09b.
- No se inventan reglas de juego: lo que no está decidido queda como decisión abierta.
- Markdown válido para la configuración del repositorio (revisión manual: no tengo terminal; lo valida `docs-markdown` en el CI).
- Parte 2: cada mensaje pedido en el encargo tiene un `type` único en `contract/schemas/` y aparece en las tablas de `contract/README.md`, sección 5. Cada código de error está en `errorCode` y en la tabla de la sección 6.
- Parte 2: cada ejemplo de `contract/examples/` valida contra su esquema. Revisión manual (sin terminal); la comprobación real la hace `contract-lint`.
- Parte 2: ningún esquema de lo que recibe el cliente admite la marca `orderMatters` (las definiciones públicas la excluyen con `unevaluatedProperties`), y la vista solo tiene la mano del que mira (regla documentada; la comprueban los tests).
- Parte 2: hay al menos 3 cartas completas del set base: Bruto orco (gasto y aliado), Influencia (autosacrificio) y Toque mortal (marca), más Lys, Matón callejero, Chamán lobo, Gema de fuego y las 2 cartas de prueba.

## Supuestos

- Las decisiones H-N, I-N y las propuestas aprobadas son las de `huecos-de-reglas.md` v4. Cuando dos se contradicen, manda la posterior (H-12 cambiada sobre la versión anterior; H-13 sobre H-5; H-8 sobre H-4).
- El ADR 001 se marca aceptado porque el humano cerró DA-01, DA-02, DA-03 y DA-06, mergeó T-002 y T-003 sobre él y en este encargo cierra DA-10. Las decisiones que siguen abiertas no cambian el stack ni la arquitectura.
- El set base no tiene cartas que, en el turno de un jugador, necesiten la mano o el mazo del rival. El ADR 002 se apoya en eso y lo deja como condición para cartas futuras.
- Parte 2: para que D-57 sea determinista y no exponga información oculta, agrego dos complementos técnicos (D-67): desempate final por el creador, y "lo público lo decide la copia más nueva; lo privado, su dueño". Los marco como revisables por el humano.
- Parte 2: "fecha y hora" de D-57 se interpreta como la última modificación de cada copia, con el reloj de su juego. Consecuencia anotada en el ADR 002: si un turno llega y la huella no coincide, suele ganar la copia del receptor.
- Parte 2: los esquemas no llevan `$schema` porque la herramienta de escritura bloquea archivos que apuntan a un esquema remoto (primer intento rechazado). El dialecto lo fija el validador; queda como DA-12 en el ADR 001.
- Parte 2: los valores de cartas de los ejemplos salen de `hero-realms-referencia.md`, sección 9, y los nombres de `nombres-de-cartas.md`. Los identificadores de carta son el nombre en inglés en minúsculas con guiones (`orc-grunt`, `lys-the-unseen`); la lista completa la escribe Backend con los JSON reales.

## Vuelta atrás

- Solo documentos. Se revierte con `git revert` del commit o cerrando el PR sin mergear.
- Si el humano rechaza el ADR 002, se marca `rechazado`, se reabre DO-12 en el diseño y se quita la enmienda de la opción C en el ADR 001.

## Jobs de CI

- Parte 1: ninguno (solo documentos; los cubre `docs-markdown`).
- Parte 2: `contract-lint`. No tengo terminal ni red, así que no puedo probar comandos ni confirmar versiones: no invento ninguna. La sesión principal fija las versiones exactas y prueba los comandos en local antes de crear el job.
  - Validador propuesto: `ajv-cli` con el plugin `ajv-formats`, en modo JSON Schema 2020-12 (`--spec=draft2020`) y estricto (`--strict=true`). Versión exacta de los dos: **pendiente de fijar por la sesión principal**. Alternativa: `check-jsonschema` (Python), también con versión exacta.
  - Paso 1: compilar cada archivo de `contract/schemas/` con los demás como referencias.
  - Paso 2: validar los ejemplos por grupo:

    | Ejemplos | Esquema |
    |---|---|
    | `contract/examples/messages/*.json` | `contract/schemas/message.schema.json` |
    | `contract/examples/cards/*.json` | `contract/schemas/cards.schema.json` |
    | `contract/examples/config/*.json` | `contract/schemas/config.schema.json` |
    | `contract/examples/invitation/*.json` | `contract/schemas/invitation.schema.json` |
    | `contract/examples/result/*.json` | `contract/schemas/result.schema.json` |

  - Forma del comando por grupo: `npx.cmd --yes ajv-cli@<pendiente> validate --spec=draft2020 --strict=true -c ajv-formats@<pendiente> -s <esquema> -r <los demás esquemas> -d <ejemplos>`. Con `ajv-cli`, el esquema de `-s` no debe repetirse en `-r` (da error de `$id` duplicado); la sesión principal ajusta la lista.
  - Paso 3 (ronda 1 de revisión): los ejemplos negativos deben fallar. `contract/examples/invalid/messages/*.json` contra `message.schema.json` y `contract/examples/invalid/cards/*.json` contra `cards.schema.json`, con `ajv test ... --invalid`. El job falla si alguno valida.
  - El job usa `paths: contract/**` y versiones exactas.
  - Riesgo conocido: la comprobación `strictTypes` de `ajv` puede rechazar subesquemas que usan `properties` sin `type: object` propio, porque el tipo llega por `$ref` (los mensajes heredan del sobre y los eventos de `eventBase`). Si pasa, la opción aceptable es desactivar solo esa comprobación (`--strict-types=false` o su equivalente) y mantener el resto del modo estricto. Cualquier otro error del modo estricto se reporta como petición al Arquitecto en `docs/03-tareas.md`; no se desactiva sin decisión.

@humano: añadir job contract-lint
