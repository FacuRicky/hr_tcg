# Plan T-009 (Frontend): esqueleto del frontend

Agente: Frontend. Tarea: T-009 de `docs/03-tareas.md`. Base: ADR 001 (secciones 3.3 a 3.6, 3.12, 5 y enmienda de la sección 8).

## Alcance

Se crea el proyecto Godot 4.7.2 stable .NET en `frontend/`, sin lógica de juego:

| Archivo | Contenido |
|---|---|
| `frontend/project.godot` | Nombre visible `HR TCG`, escena principal `res://scenes/Main.tscn`, ensamblado `HrTcg`. |
| `frontend/HrTcg.csproj` | `Godot.NET.Sdk/4.7.2`, `net10.0`, `Nullable` habilitado, `TreatWarningsAsErrors` en `true`. Sin referencias a `backend/` ni paquetes NuGet. |
| `frontend/HrTcg.sln` | Solución con el proyecto, generada con `dotnet new sln --format sln` (Godot no la crea al compilar). |
| `frontend/scenes/Main.tscn` | Nodo raíz `Control` con un `Label` "HR TCG". |
| `frontend/scripts/Main.cs` | Script de la escena principal; escribe un mensaje al cargar. |
| `frontend/scripts/Net/IGameConnection.cs` | Interfaz de red del cliente (ADR 001, regla 4). Solo firmas y comentarios. |
| `frontend/scripts/Presentation/ICardRenderer.cs` | Interfaz de presentación de cartas (ADR 001, sección 3.12). Solo firma y comentario. |
| `frontend/**/*.cs.uid` | Los genera Godot 4.7 junto a cada script. Se versionan. |

Fuera de alcance: implementaciones de las interfaces, RPC, ENet, adaptador de servidor, menú y mesa (T-024 a T-026), referencias a `backend/` (se agregan en T-024 o T-026), `frontend/tests/` (agente Tests), jobs de CI (los añade el humano).

Decisiones de diseño de las interfaces:

- `IGameConnection` usa mensajes como `string` JSON del contrato (`SendAsync`, evento `MessageReceived`, evento `Closed`, `CloseAsync`). Los tipos se cambian por los DTOs de `backend/Protocol/` cuando se referencie ese proyecto (T-026).
- `ICardRenderer.Render(string cardId)` devuelve un `Control`. El parámetro pasa a ser el DTO de carta del contrato en T-025.
- Ninguna usa RPC, `MultiplayerPeer`, `MultiplayerSynchronizer` ni `MultiplayerSpawner`.

## Criterios de éxito

1. `dotnet build frontend/HrTcg.sln` termina con 0 advertencias y 0 errores.
2. `dotnet format frontend/HrTcg.sln --verify-no-changes` termina con código 0.
3. `godot --headless --path frontend --build-solutions --quit` abre el proyecto, compila la solución y termina con código 0.
4. `godot --headless --path frontend --quit-after 5` carga la escena principal y ejecuta el script C# (se ve `HR TCG: escena principal cargada`).
5. El objetivo es `net10.0`.
6. Sin referencias a `backend/`, sin `frontend/tests/` y sin archivos generados sin ignorar.

## Supuestos

- Godot 4.7.2 stable .NET, en la variable de entorno `GODOT` (ejecutable `_console`). SDK .NET 10.0.405 (`global.json`).
- Perfil de renderizado `Forward Plus` (el predeterminado de Godot). Se puede cambiar más adelante sin tocar código.
- El nombre del ensamblado y del espacio de nombres es `HrTcg`. El nombre visible `HR TCG` es provisional.
- Las carpetas `scripts/Net/` y `scripts/Presentation/` son la capa de red y la de presentación para los chequeos de RPC del ADR 001, sección 5 (regla 4).

## Resultado de net10.0

Godot 4.7.2 .NET compila y ejecuta el proyecto con `net10.0` sin problemas (build con Godot y con `dotnet build`, y arranque de la escena). No hace falta bajar a `net8.0`.

## Comandos de los jobs de CI (probados en local)

Todos se ejecutan desde la raíz del repositorio, con el SDK de `global.json`.

### frontend-lint

```powershell
dotnet format frontend/HrTcg.sln --verify-no-changes
```

Resultado local: código 0.

Chequeos de texto del ADR 001, sección 5 (reglas 4 y 6), propuestos para el mismo job. Se ejecutan con `pwsh` (en el runner Linux, `shell: pwsh`; en Windows sirve también PowerShell 5.1). Los separadores se normalizan a `/`, así que los filtros de ruta valen en los dos sistemas. Terminan con código 1 si hay coincidencias y con 0 si no. La variable `LINT_ROOT` (opcional, por defecto `frontend`) permite probarlos sobre otra carpeta.

```powershell
$root = if ($env:LINT_ROOT) { $env:LINT_ROOT } else { 'frontend' }
$files = @(Get-ChildItem $root -Recurse -File -Include *.cs, *.tscn, *.tres |
  ForEach-Object { [pscustomobject]@{ Path = $_.FullName; Rel = ($_.FullName -replace '\\', '/'); Ext = $_.Extension } } |
  Where-Object { $_.Rel -notmatch '/(\.godot|obj|bin)/' })
$bad = @()
# Regla 4: RPC y MultiplayerPeer solo dentro de frontend/scripts/Net/Impl/ (implementacion de red).
$cs = @($files | Where-Object { $_.Ext -eq '.cs' -and $_.Rel -notmatch '/scripts/Net/Impl/' })
if ($cs.Count) { $bad += Select-String -CaseSensitive -Path $cs.Path -Pattern '\[Rpc', '\.Rpc\(', 'RpcId\(', 'MultiplayerPeer' }
# Regla 6: sin MultiplayerSynchronizer ni MultiplayerSpawner en .cs, .tscn ni .tres.
if ($files.Count) { $bad += Select-String -CaseSensitive -Path $files.Path -Pattern 'MultiplayerSynchronizer', 'MultiplayerSpawner' }
if ($bad.Count) {
  $bad | ForEach-Object { "$($_.Path):$($_.LineNumber): $($_.Line.Trim())" }
  exit 1
}
exit 0
```

Prueba de que el chequeo falla cuando debe (sesión principal, PowerShell 5.1, carpetas de prueba en `.tmp/t009-casos/` creadas con `LINT_ROOT`):

| Caso | Contenido | Esperado | Obtenido |
| --- | --- | --- | --- |
| `conrpc` | `scripts/A.cs` con `[Rpc]` fuera de `Net/Impl/` | 1 | 1 |
| `sin` | `scripts/A.cs` sin patrones | 0 | 0 |
| `impl` | `scripts/Net/Impl/Enet.cs` con `[Rpc]` | 0 | 0 |
| `rule6` | `scenes/M.tscn` con un nodo `MultiplayerSynchronizer` | 1 | 1 |
| `frontend/` real | el esqueleto de esta tarea | 0 | 0 |

El caso con RPC no se llama `con` porque `CON` es un nombre reservado en Windows y la carpeta no se puede crear.

La carpeta `scripts/Net/Impl/` (con `I` mayúscula) es una propuesta para las implementaciones de red (T-026): el humano o el Arquitecto la confirman al definir el job. En este esqueleto no hay coincidencias porque `IGameConnection` no usa RPC. Los comentarios de `IGameConnection.cs` mencionan "RPC" sin la sintaxis buscada, así que no coinciden con los patrones.

### frontend-build

```powershell
dotnet build frontend/HrTcg.sln
& $env:GODOT --headless --path frontend --build-solutions --quit
```

Resultado local: la primera termina con 0 advertencias y 0 errores; la segunda con código 0.

Se recomienda `dotnet build frontend/HrTcg.sln` sin `-c`: el SDK de Godot define sus propias configuraciones (`Debug`, `ExportDebug`, `ExportRelease`) y `-c Release` no es una de ellas.

En el runner hace falta Godot 4.7.2 stable .NET con versión fija (en Windows, el ejecutable `Godot_v4.7.2-stable_mono_win64_console.exe`; en Linux, el equivalente `mono_linux_x86_64`). La URL de descarga de Godot para Linux y su hash quedan pendientes para T-011, cuando se arme el job. La exportación con plantillas no se probó en T-009: las plantillas de exportación no están instaladas y llegan con T-034 (ejecutable de Windows).

Comprobación opcional de arranque de la escena:

```powershell
& $env:GODOT --headless --path frontend --quit-after 5
```

Resultado local: código 0 y mensaje `HR TCG: escena principal cargada`.

## Vuelta atrás

Borrar `frontend/` (todo su contenido es nuevo en esta tarea) y este plan. No hay cambios en otras carpetas. `.godot/` queda ignorado por `.gitignore`.

## Dudas abiertas

- Perfil de renderizado (`Forward Plus` frente a `Compatibility`): decisión de T-025 con el arte.
- Ubicación exacta de las implementaciones de red (`scripts/Net/Impl/` propuesta) para el chequeo de la regla 4: la confirma el job de CI.
- `dotnet new sln` asigna la configuración `Release` al `Debug` del proyecto (Godot no define `Release` como los proyectos .NET normales). `dotnet build frontend/HrTcg.sln` compila en `Debug`. Para exportar, Godot usa sus propias configuraciones (`ExportDebug`, `ExportRelease`) y no pasa por la solución.

@humano: añadir job frontend-lint y frontend-build
