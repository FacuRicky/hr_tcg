# Plan T-007b - Arquitecto: reproducción de turnos en la partida libre

Rama: `docs/T-007b-reproduccion-turnos-contrato`.

## Alcance

Decisiones del humano que se registran sin reabrirlas:

| Decisión del humano | Dónde queda |
|---|---|
| La partida libre se desincroniza como máximo una ronda. Mecanismo principal: reproducción de turnos (cada juego guarda los registros de la última ronda con número de turno y huella; al reconectarse o al recibir un turno se compara el último turno en común; si coincide, el que va atrás aplica con el motor los turnos que le faltan; si no, respaldo D-57/D-67). | ADR 002, secciones 2 y 3.6; README §10.4 y §10.6; `p2p.hello.lastTurns`, `p2p.catchUp`, `p2p.catchUpAck`; RF-09b, CL-31 a CL-33, D-70. |
| D-67 confirmada tal como está. | `docs/02` D-67. |
| `strictTypes` y `strictRequired` desactivados en `contract-lint`. | README §13; D-71; este plan. |

Además, se cierran las sugerencias 1 a 3 de la ronda 2 de `docs/reviews/T-007.md`:

1. `addedToOwnerDiscard` de una instancia que la ganadora tiene en su mano o mazo: no se aplica y queda `copiesDiverged` con `unresolved: true` (README §10.5, ADR 002 §3.6).
2. Una carta rechazada (`unknownInstance`) sale del juego en las dos copias (ADR 002 §3.9).
3. Una carta propia que la proyección pone en una zona del rival se queda ahí (ADR 002 §3.6, README §10.5).

Archivos:

- `contract/schemas/p2p.schema.json`: `turnMark`, `turnRecordFields`/`turnRecord`, `hello.lastTurns`, `catchUp`, `catchUpAck`; `turn` reutiliza los campos del registro.
- `contract/examples/messages/`: `p2p-hello.json` (con `lastTurns`), `p2p-catch-up.json`, `p2p-catch-up-ack.json` nuevos.
- `contract/examples/invalid/messages/p2p-catch-up-mas-de-una-ronda.json` (negativo: 3 registros).
- `contract/README.md`: estado, §5.4, §10.4, §10.5, §10.6 nueva, §13, §14.
- `docs/adr/002-sincronizacion-partida-libre.md`.
- `docs/02-diseno-solucion.md`: v2.2.

## Criterios de éxito

- Los esquemas compilan y los ejemplos válidos validan; el negativo falla solo por `maxItems` de `records`.
- Cada paso del flujo de reconexión tiene mensaje, respuesta y caso de respaldo definido, sin tocar la mano ni el mazo del otro.
- ADR 002, README y `docs/02` dicen lo mismo (revisión a mano: no tengo terminal).

## Comandos para el job `contract-lint` (T-011)

Versiones probadas por la sesión principal en T-007: `ajv` 8.20.0 y `ajv-formats` 3.0.1 (`Ajv2020`, `strict: true`). Por decisión del humano (D-71), con `strictTypes: false` y `strictRequired: false`: las propiedades llegan por `$ref`, `allOf` o `if/then` y esas dos comprobaciones fallan sin que haya errores de contenido. Con `ajv-cli`:

```text
npx.cmd --yes ajv-cli@<versión fijada en T-011> validate --spec=draft2020 --strict=true --strict-types=false --strict-required=false -c ajv-formats@3.0.1 -s contract/schemas/message.schema.json -r "<los demás esquemas>" -d "contract/examples/messages/*.json"
npx.cmd --yes ajv-cli@<versión fijada en T-011> test --spec=draft2020 --strict=true --strict-types=false --strict-required=false -c ajv-formats@3.0.1 -s contract/schemas/message.schema.json -r "<los demás esquemas>" -d "contract/examples/invalid/messages/*.json" --invalid
```

@humano: añadir job contract-lint (T-011), con estas opciones.

## Supuestos y decisiones del Arquitecto

- Una ronda en 1 contra 1 son 2 turnos: `records` tiene como máximo 2 elementos y `lastTurns` como máximo 3 marcas (la base y los 2 turnos guardados). 2 contra 2 obligaría a subirlos.
- Último turno en común: el `lastTurnNumber` menor de los dos `p2p.hello`. Tiene que estar en los `lastTurns` de los dos con la misma huella.
- Un atraso de 2 turnos incluye siempre un turno del que va atrás (los turnos alternan). Ese turno se reproduce con su propio generador y su mano y mazo; si lo revelado no coincide con su copia, es `illegal-turn` y se pasa al respaldo.
- El contrato no está implementado todavía (T-008 en adelante): estos cambios no suben `protocolVersion` y el documento pasa a v1.1.0 (D-72). Revisable por el humano.

## Vuelta atrás

Revertir el commit de la rama. Ningún código depende todavía del contrato.
