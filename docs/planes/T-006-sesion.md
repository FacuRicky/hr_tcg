# T-006 - Fijar el SDK de .NET y registrar las herramientas (sesión principal)

Rama: `chore/T-006-fijar-sdk` (sin sufijo: `global.json` está en la raíz, fuera de las rutas de los agentes).

## Alcance

- `global.json`: SDK `10.0.405` con `rollForward: latestPatch` (acepta parches más nuevos de la misma banda 10.0.4xx, nunca otra banda ni otra versión mayor). Cierra la parte del SDK de DA-04 del ADR 001.
- `docs/03-tareas.md`: T-003 y T-006 hechas.

## Herramientas verificadas en el PC del humano

| Herramienta | Versión | Cómo se verificó |
|---|---|---|
| .NET SDK | 10.0.405 | `dotnet --list-sdks`; `dotnet --version` en la raíz del repositorio devuelve `10.0.405` con `global.json`. |
| Godot | 4.7.2 stable .NET (`4.7.2.stable.mono.official.ed1daf0bf`) | `& $env:GODOT --version` |

Los agentes encuentran Godot con la variable de entorno `GODOT`, que apunta a `Godot_v4.7.2-stable_mono_win64_console.exe`. La ruta personal no se guarda en el repositorio.

## Criterios de éxito

- `dotnet --version` en la raíz devuelve `10.0.405`.

## Fuera de alcance

- Versión de xUnit (la otra mitad de DA-04): la fija el agente Tests en la base de tests.
- Que Godot 4.7.2 acepte `net10.0` como target: se comprueba en el esqueleto del frontend.

## Vuelta atrás

`git revert` del merge. Sin `global.json`, `dotnet` usa el SDK más nuevo instalado.
