# Plan T-008 - Esqueleto del backend (agente Backend)

## Alcance

Crear en `backend/` la solución y los proyectos vacíos, sin lógica de juego:

| Archivo | Contenido |
|---|---|
| `backend/HeroRealms.slnx` | Solución. El SDK 10.0.405 crea `.slnx` con `dotnet new sln`, así que se usa ese formato. |
| `backend/Directory.Build.props` | Propiedades comunes: `net10.0`, `Nullable`, `ImplicitUsings`, `TreatWarningsAsErrors`, `LangVersion`, y `AssemblyName` y `RootNamespace` como `HeroRealms.<Proyecto>`. |
| `backend/Rules/` | Biblioteca. Sin referencias. |
| `backend/Protocol/` | Biblioteca. Referencia a `Rules`. |
| `backend/Server/` | Biblioteca. Referencias a `Rules` y `Protocol`. |
| `backend/Ai/` | Biblioteca. Referencia solo a `Protocol` (ADR 001, sección 3.4 y enmienda T-007). |
| `backend/Sim/` | Consola. Referencias a `Rules`, `Protocol`, `Server` y `Ai` (ADR 001, sección 3.4). |

Cada biblioteca tiene un `AssemblyMarker.cs` (clase estática vacía). `Sim/Program.cs` imprime una línea y devuelve 0.

Fuera de alcance: `backend/Tests/` (agente Tests, T-010), lógica de reglas, DTOs, datos de cartas, archivos de gobierno y `.gitignore`.

## Criterios de éxito

- `dotnet build` de la solución en Release termina con 0 advertencias y 0 errores.
- `dotnet format --verify-no-changes` termina con código 0.
- `dotnet run --project backend/Sim` imprime una línea y termina con código 0.
- Ninguna referencia a Godot (`using Godot`, `GodotSharp`, `Godot.NET.Sdk`) en `backend/`.
- Sin paquetes NuGet.

## Supuestos y decisiones

- **Formato `.slnx`.** Es el que genera el SDK fijado. Los comandos de CI lo reciben igual que un `.sln`.
- **Dependencias de `Ai`.** El ADR dice que la IA solo usa los tipos de DTOs, no el motor ni el servidor. `Ai` referencia solo `Protocol`, con `DisableTransitiveProjectReferences` para que `Rules` (referenciado por `Protocol`) no sea visible al compilar `Ai`. Si cuando existan los DTOs la IA necesita algún tipo de `Rules`, se consulta al Arquitecto.
- **Dependencias de `Sim`.** El pedido de la tarea decía `Rules` y `Ai`. El ADR (sección 3.4) dice Motor, DTOs, Servidor e IA, y la enmienda dice que el simulador usa la IA a través del servidor de partida en memoria. Se sigue el ADR.
- **Nombres de ensamblado `HeroRealms.*`.** Evita ensamblados llamados `Server` o `Rules` a secas. El test de aislamiento de T-010 tendrá que buscar ensamblados que empiecen por `HeroRealms.`.
- `Directory.Build.props` queda en `backend/` y también lo heredará `backend/Tests/`. Con `AssemblyName` y `TreatWarningsAsErrors` globales, T-010 puede sobrescribir lo que necesite en su `.csproj`.
- `.gitignore` ya cubre `bin/` y `obj/`. No hace falta cambiarlo.

## Vuelta atrás

Todo es nuevo y está dentro de `backend/` y de este plan. Para revertir basta con quitar `backend/` (menos `backend/Tests/`, que no existe todavía) y este archivo, o revertir el commit. No toca nada más.

## Comandos de CI (probados en local, SDK 10.0.405, desde la raíz del repositorio)

Los dos comandos terminaron con código 0.

| Job | Comando | Resultado local |
|---|---|---|
| `backend-lint` | `dotnet format backend/HeroRealms.slnx --verify-no-changes` | Código 0, sin salida. |
| `backend-build` | `dotnet build backend/HeroRealms.slnx -c Release` | Código 0, 0 advertencias, 0 errores. |

Notas para quien escriba los jobs:

- `backend-lint` debe sumar el chequeo de aislamiento del ADR 001, sección 5: sin `using Godot`, `GodotSharp` ni `Godot.NET.Sdk` en `backend/`. Esa parte se probará cuando T-010 defina el chequeo.
- Prueba opcional del ejecutable: `dotnet run --project backend/Sim -c Release` (código 0).
- Los dos jobs pueden usar `actions/setup-dotnet` con `global-json-file: global.json`. El SDK no necesita Godot.
- Con `paths: backend/**`, o un chequeo de existencia de `backend/HeroRealms.slnx`.

- `LangVersion` no se fija en `Directory.Build.props` (la regla del proyecto prohíbe `latest`). Con `net10.0` el valor por defecto es C# 14.
- Pendiente para T-010/T-011: el chequeo de determinismo de `backend/Rules/` (`new Random()` sin semilla, `Random.Shared`, `Guid.NewGuid`, `DateTime.Now`, `DateTime.UtcNow`, `Environment.TickCount`) y el chequeo de Godot en `backend/` todavía no existen.
- Pendiente para T-011: fijar `actions/setup-dotnet` por SHA de commit.
- Para T-019/T-022: con `DisableTransitiveProjectReferences` en `Ai`, un DTO de `Protocol` que exponga tipos de `Rules` en su API pública hace fallar la compilación de `Ai` (CS0012). Es intencional.

@humano: añadir job backend-lint y backend-build
