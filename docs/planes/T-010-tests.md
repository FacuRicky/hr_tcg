# Plan T-010 - Base de tests (agente Tests)

Tarea T-010 de `docs/03-tareas.md`. Base: ADR 001, secciones 3.1, 3.3, 3.4 y 5; planes T-008 y T-009.

## Alcance

| Archivo | Contenido |
|---|---|
| `backend/Tests/Tests.csproj` | Proyecto xUnit v2, `net10.0`. Hereda `backend/Directory.Build.props` (ensamblado `HeroRealms.Tests`). Referencia `Rules`, `Protocol`, `Server` y `Ai` (ADR 001, sección 3.4). No referencia `Sim`. |
| `backend/Tests/Aislamiento/ChequeosDeAislamiento.cs` | Funciones puras de chequeo: nombres que empiezan por `Godot`, Godot en un `.csproj`, proyectos referenciados, propiedad MSBuild. |
| `backend/Tests/Aislamiento/RepositorioBackend.cs` | Localiza `backend/` subiendo desde el directorio de salida hasta `HeroRealms.slnx` y carga los `.csproj`. |
| `backend/Tests/Aislamiento/AislamientoDeBackendTests.cs` | Tests sobre el código real de `backend/`. |
| `backend/Tests/Aislamiento/ChequeosDeAislamientoTests.cs` | Tests de las funciones de chequeo con datos simulados (demuestran que fallan cuando deben). |
| `docs/planes/T-010-tests.md` | Este plan. |

Fuera de alcance: agregar el proyecto a `backend/HeroRealms.slnx` (archivo del Backend), instalar nada en `frontend/`, tests de determinismo y de estado serializable (no hay motor), jobs de CI (`.github/`).

## Criterios de éxito

1. `dotnet build backend/Tests/Tests.csproj -c Release` con 0 advertencias y 0 errores (la base usa `TreatWarningsAsErrors`).
2. `dotnet test backend/Tests/Tests.csproj -c Release --logger trx` con todos los tests en verde y un `.trx` generado.
3. `dotnet format backend/Tests/Tests.csproj --verify-no-changes` con código 0.
4. Los chequeos de aislamiento fallan cuando deben: se prueban con listas de referencias y XML de `.csproj` simulados.
5. Todos los paquetes NuGet con versión exacta.

## Resultado

Todos los comandos se corrieron una vez por criterio, desde la raíz del repositorio, con el SDK 10.0.405. El primer `dotnet test` falló por la causa descrita en "xUnit: elección de versión" y se corrigió cambiando de paquetes; el segundo intento terminó en verde.

| Comando | Código | Resultado |
|---|---|---|
| `dotnet build backend/Tests/Tests.csproj -c Release` | 0 | 0 advertencias, 0 errores (con los paquetes de xunit.v3, antes del cambio) |
| `dotnet test backend/Tests/Tests.csproj -c Release --logger trx` con xunit.v3 4.0.4 | 1 | Error del SDK 10: `Testing with VSTest target is no longer supported by Microsoft.Testing.Platform on .NET 10 SDK and later` |
| `dotnet test backend/Tests/Tests.csproj -c Release --logger trx` con xunit 2.9.3 | 0 | 25 superados, 0 fallidos, 0 omitidos, 127 ms. TRX en `backend/Tests/TestResults/` (ignorado por Git). Compiló sin advertencias. |
| `dotnet format backend/Tests/Tests.csproj --verify-no-changes` | 0 | Sin salida |

Los 25 tests: 11 sobre el código real de `backend/` (`AislamientoDeBackendTests`) y 14 de las funciones de chequeo con datos simulados (`ChequeosDeAislamientoTests`).

Demostración de que el chequeo falla cuando debe (`ChequeosDeAislamientoTests`, en verde porque afirman que la violación se detecta):

- Lista simulada `System.Runtime, GodotSharp, HeroRealms.Rules, Godot.NET.Sdk, godotsharpeditor` devuelve `GodotSharp`, `Godot.NET.Sdk` y `godotsharpeditor`.
- Una lista sin ningún nombre `Godot*` (incluido `Newtonsoft.Godotless`) no devuelve nada, así que no hay falsos positivos.
- Cinco `.csproj` simulados con SDK de Godot, `PackageReference` o `Reference` a `GodotSharp`, `<Sdk Name="Godot...">` o `ProjectReference` a `frontend\HrTcg.csproj` se marcan.
- Un `Ai.csproj` simulado que referencia `Rules` aparece con `Rules` en la lista de proyectos referenciados y deja de ser igual a `{Protocol}`.
- No se modificó ningún archivo de producción para forzar un fallo real.

## xUnit: elección de versión (cierra la parte xUnit de DA-04)

**Versión elegida: xUnit v2, `xunit` 2.9.3**, con `xunit.runner.visualstudio` 3.1.5 y `Microsoft.NET.Test.Sdk` 18.13.0, todos con versión exacta en `backend/Tests/Tests.csproj`.

Cómo se confirmó: `dotnet package search <paquete> --exact-match --format json` (nuget.org, solo versiones estables; código de salida 0). Última estable de cada paquete:

| Paquete | Última estable |
|---|---|
| `xunit` | 2.9.3 |
| `xunit.v3` | 4.0.4 |
| `xunit.runner.visualstudio` | 4.0.2 (3.1.5 es la última 3.x) |
| `Microsoft.NET.Test.Sdk` | 18.13.0 |

Por qué v2 y no `xunit.v3` 4.0.4, que es más reciente:

- `xunit.v3` 4.0.4 depende de `xunit.v3.mtp-v2` (nuspec del paquete restaurado) y trae `Microsoft.Testing.Platform.MSBuild` 2.5.3. Con el SDK 10.0.405, `dotnet test <csproj>` termina con código 1 y el error de arriba, salvo que el repositorio active `Microsoft.Testing.Platform` en `global.json` (`"test": { "runner": "Microsoft.Testing.Platform" }`).
- `global.json` no es de este agente (ADR 001, sección 3.13). Además, con ese modo `--logger trx` ya no vale: el reporte TRX se pide con `--report-xunit-trx` o `--report-trx` y la guía del pipeline (sección 11) y de este agente usan `--logger trx`.
- xUnit v2 2.9.3 con el adaptador de VSTest funciona hoy con `dotnet test ... --logger trx`, sin tocar archivos de gobierno. xUnit v2 sigue recibiendo parches y no tiene fecha de retiro conocida por mí; no puedo confirmarlo con un comando.
- Si el humano prefiere xUnit v3: pedir a la sesión principal el cambio de `global.json` y los comandos de CI con MTP, y cambiar tres líneas de `Tests.csproj` (`xunit.v3` 4.0.4 en lugar de `xunit`, sin `Microsoft.NET.Test.Sdk` ni `xunit.runner.visualstudio`). Los tests no cambian de código: usan `Fact`, `Theory`, `InlineData`, `MemberData` y `TheoryData`, que existen igual en v3. No se probó esta variante con MTP activado.

@arquitecto: registrar version de xUnit en DA-04 (xUnit v2 `xunit` 2.9.3, `xunit.runner.visualstudio` 3.1.5, `Microsoft.NET.Test.Sdk` 18.13.0; `xunit.v3` 4.x descartado por exigir Microsoft.Testing.Platform y un cambio en `global.json`).

## Supuestos y decisiones

- **Ubicación: `backend/Tests/`.** El ADR 001 (secciones 3.4 y 3.13) y la sección 4 del pipeline nombran `backend/Tests/`, y `scripts/ci/check-pr.sh` lo reconoce como ruta de test (línea 63: `backend/Tests/*`). `backend/<Nombre>.Tests/` también está permitido, pero no aporta nada. `AssemblyName` queda `HeroRealms.Tests` por `Directory.Build.props`.
- **Sin criterios CA-NNN.** Estos tests verifican reglas de arquitectura (ADR 001, sección 5), no criterios de aceptación de negocio. Cada test cita su regla del ADR en un comentario.
- **Los tests leen `backend/` desde el disco.** Localizan la carpeta subiendo desde el directorio de salida hasta `HeroRealms.slnx`. Si no la encuentran, fallan (no se saltan).
- **Limitación de `GetReferencedAssemblies()`.** El compilador quita de los metadatos las referencias que el código no usa. Con los ensamblados vacíos (solo `AssemblyMarker`) la lista no trae ningún `HeroRealms.*` ni `Godot*`, así que los tests por reflexión hoy no pueden fallar. Se escriben igual (los pide el ADR, sección 5) y están marcados en su nombre y su comentario (`..._ReflexionSinCodigoAun`, `..._SinCodigoAun`): hoy solo comprueban que el ensamblado tiene el nombre esperado y que la lista no contiene lo prohibido. La comprobación que sí distingue hoy es la de los `.csproj` (XML):
  - dependencias de proyecto de `Rules`, `Protocol`, `Server` y `Ai` iguales a la tabla del ADR 001, sección 3.4;
  - `Ai` sin `Rules` ni `Server` y con `DisableTransitiveProjectReferences=true` (decisión de T-008: sin esa propiedad `Ai` vería `Rules` a través de `Protocol`);
  - ningún `.csproj` de `backend/` ni `Directory.Build.props` con SDK, paquete o referencia de Godot, ni `ProjectReference` a `frontend/`.
- **El chequeo de `.csproj` mira lo declarado, no lo compilado.** Cuando existan tipos en cada ensamblado, los tests de reflexión empiezan a proteger sin cambios.
- **Fuera: determinismo y estado serializable.** No hay motor. Quedan pendientes para la primera tarea del motor (T-013 con T-018): "misma configuración, semilla e intenciones dan el mismo estado final" y "guardar a mitad de partida, restaurar y continuar da el mismo resultado". También quedan pendientes de otras tareas: el ida y vuelta de DTOs, las intenciones inválidas, los tokens de un solo uso y las vistas sin información oculta (ADR 001, sección 5).
- **Chequeos de texto de CI** (`using Godot` en `.cs`, y `new Random()`, `Random.Shared`, `Guid.NewGuid`, `DateTime.Now`, `DateTime.UtcNow`, `Environment.TickCount` en `backend/Rules/`): no se escribieron como tests. Los define el job `backend-lint` (ver T-008, plan) o un test de texto cuando exista código en `Rules/`.

## Frontend: herramienta de pruebas de Godot (propuesta, sin instalar nada)

No se creó nada en `frontend/`. Esto es investigación para que el humano decida.

**Candidata: gdUnit4Net** (paquetes `gdUnit4.api`, `gdUnit4.test.adapter`, `gdUnit4.analyzers`). Versiones estables en nuget.org (`dotnet package search ... --exact-match`, código 0):

| Paquete | Última estable | Notas |
|---|---|---|
| `gdUnit4.api` | 5.0.0 | Depende de `GodotSharp` 4.4.0 y `net8.0`/`net9.0`. Desde la 5.0.0 los tests que no usan Godot corren sin el runtime de Godot; los que usan nodos o escenas llevan `[RequireGodotRuntime]`. |
| `gdUnit4.test.adapter` | 3.2.0 | Exige Godot 4.7 o más nuevo, apunta a `net8.0` y `net10.0` y depende de `gdUnit4.api` 5.1.0-rc6 (prerelease) y `GodotSharp` 4.7.0. |
| `gdUnit4.analyzers` | 1.1.0 | Opcional. |

Hallazgos de la lectura de los nuspec (restaurados en una carpeta de prueba de `.tmp/`, sin tocar el repositorio):

- El adaptador 3.2.0 es compatible con Godot 4.7.2 por versión mínima, pero necesita una `gdUnit4.api` prerelease (5.1.0-rc6). Con la `gdUnit4.api` 5.0.0 estable, el restore falla con `NU1605` (degradación de paquete). Por tanto hoy hay dos caminos: adaptador 3.2.0 con `gdUnit4.api` 5.1.0-rc6 (prerelease, versión exacta), o un adaptador 3.1.x con `gdUnit4.api` 5.0.0 (no se comprobó su compatibilidad con Godot 4.7.2).
- La ejecución con `dotnet test` usa el adaptador de VSTest (`Microsoft.NET.Test.Sdk`) y lanza Godot en modo headless. Según la documentación del proyecto (no verificada aquí), se le indica el ejecutable con la variable de entorno `GODOT_BIN` y las opciones en un `.runsettings` (`<GdUnit4><Parameters>--headless</Parameters></GdUnit4>`). Que el adaptador de VSTest funcione con `dotnet test` en el SDK 10 no se probó (el error de xunit.v3 de arriba es propio de Microsoft.Testing.Platform).
- Los chequeos del job `frontend-lint` (T-009) buscan `[Rpc`, `.Rpc(`, `RpcId(` y `MultiplayerPeer` en todo `frontend/**/*.cs` fuera de `scripts/Net/Impl/`: los tests de `frontend/tests/` no deben contener esas cadenas, o el job tiene que excluir `tests/`.

**Cómo se ejecutaría con Godot 4.7.2 .NET** (propuesta, a validar en un spike):

```powershell
$env:GODOT_BIN = $env:GODOT   # ejecutable Godot_v4.7.2-stable_mono_win64_console.exe
dotnet test frontend/tests/HrTcg.Tests.csproj --settings frontend/tests/gdunit4.runsettings --logger trx
```

**Archivos ajenos que habría que cambiar** (no se tocan en esta tarea):

1. `frontend/HrTcg.csproj` (Frontend): `Godot.NET.Sdk` compila por defecto todos los `.cs` de `frontend/`, incluido `frontend/tests/`. Haría falta `<Compile Remove="tests/**" />` para que el juego no compile los tests ni exija `gdUnit4` en su ensamblado. Esto es seguro para el juego: el proyecto de tests es otro `.csproj`.
2. `frontend/HrTcg.sln` (Frontend): agregar el proyecto de tests si el job `frontend-lint` o `frontend-build` debe verlo.
3. Un `frontend/tests/HrTcg.Tests.csproj` nuevo (de este agente, en `frontend/tests/`) con referencia a `../HrTcg.csproj`, `Microsoft.NET.Test.Sdk` y los paquetes de gdUnit4Net con versión exacta. Un detalle a resolver en el spike: si un proyecto con `Godot.NET.Sdk` puede referenciarse desde otro proyecto de tests, o si hay que colocar los tests en el mismo proyecto de Godot (como recomienda la documentación del proyecto).
4. Los scripts de CI de `scripts/ci/` y el job `frontend-test` (gobierno, del humano).

**Alternativa simple:** un proyecto xUnit normal (`net10.0`, sin Godot) en `frontend/tests/` que enlaza (`<Compile Include=...>`) solo los `.cs` del cliente que no usan Godot (por ejemplo `IGameConnection`) y los prueba con una conexión falsa. No sirve para `ICardRenderer` (devuelve un `Control`) ni para escenas. Es gratis de montar y no necesita Godot en el runner, pero no cubre nada de la presentación.

**Recomendación:** no decidir ahora. Las primeras pruebas del cliente son de T-029 (mesa y red contra un servidor falso). Antes de T-029, hacer un spike corto (versiones exactas, un test de ejemplo con `GODOT_BIN`, una vez, y comprobar que `dotnet build frontend/HrTcg.sln` sigue en verde con `<Compile Remove="tests/**" />`). Hasta entonces, la lógica del cliente que no usa Godot conviene mantenerla en archivos sin referencias a Godot.

@humano: decidir herramienta de Godot (gdUnit4Net con prerelease de `gdUnit4.api`, gdUnit4Net con adaptador 3.1.x, o la alternativa simple con xUnit sin Godot).
@frontend: cuando el humano decida la herramienta, agregar `<Compile Remove="tests/**" />` a `frontend/HrTcg.csproj` (y el proyecto de tests a `frontend/HrTcg.sln` si hace falta). No hacerlo antes.

## Peticiones a otros agentes

@backend: agregar el proyecto de tests a HeroRealms.slnx (`<Project Path="Tests/Tests.csproj" />`). Hasta entonces los tests se corren con la ruta del `.csproj`. Con el proyecto en la solución, `dotnet test backend/HeroRealms.slnx -c Release --logger trx` debería funcionar, pero no se probó.

@arquitecto: registrar version de xUnit en DA-04 (ver la sección "xUnit: elección de versión").

## Comandos de CI (probados en local, SDK 10.0.405, desde la raíz del repositorio)

Los tres terminaron con código 0.

| Job | Comando | Resultado local |
|---|---|---|
| `backend-lint` (parte de tests) | `dotnet format backend/Tests/Tests.csproj --verify-no-changes` | Código 0, sin salida. Con el proyecto en la solución basta el comando de T-008 sobre `backend/HeroRealms.slnx`. |
| `backend-build` (parte de tests) | `dotnet build backend/Tests/Tests.csproj -c Release` | Código 0, 0 advertencias, 0 errores. |
| `backend-test` | `dotnet test backend/Tests/Tests.csproj -c Release --logger trx --results-directory <carpeta>` | Código 0, 25 superados. El TRX queda en `<carpeta>` (sin `--results-directory`, en `backend/Tests/TestResults/`). La opción `--results-directory` no se probó; el TRX por defecto sí. |

Notas para quien escriba el job:

- Hace falta `actions/setup-dotnet` con `global-json-file: global.json` (SDK 10.0.405), fijado por SHA. No necesita Godot.
- El job sube los `.trx` como artefacto (por ejemplo con `actions/upload-artifact`, también fijado por SHA).
- Con `paths: backend/**`, o un chequeo de existencia de `backend/Tests/Tests.csproj`.
- Los tests leen `backend/HeroRealms.slnx` y los `.csproj` del árbol de fuentes: el job debe correr sobre el checkout completo.

## Vuelta atrás

Todo es nuevo. Se revierte borrando `backend/Tests/` y este plan (o revirtiendo el commit). No hay cambios en otros archivos. `backend/Tests/bin/`, `obj/` y `TestResults/` están ignorados por Git.

@humano: añadir job backend-test

## Parte 2: frontend (gdUnit4Net) - BLOQUEADA en el paso 1

Decision del humano: gdUnit4Net con `gdUnit4.test.adapter` 3.1.x y `gdUnit4.api` 5.0.0 estable, sin prereleases. La comprobacion previa indica que esa combinacion no se puede restaurar. No se escribio ningun test ni se creo nada en `frontend/`.

### Como se confirmo

- Versiones publicadas: indice de nuget.org (`https://api.nuget.org/v3-flatcontainer/<paquete>/index.json`, lectura con `Invoke-RestMethod`, codigo 0). La descarga web directa de los nuspec esta bloqueada por los permisos del agente, asi que se leyeron del paquete restaurado en la cache de NuGet desde `.tmp/t010b-probe*/`, sin tocar el repositorio.
- `gdUnit4.test.adapter` estables: 3.0.0, 3.1.0, 3.1.1 y 3.2.0. La ultima 3.1.x es **3.1.1**.
- `gdUnit4.api` estables recientes: 4.3.1 y **5.0.0** (la ultima estable). La siguiente publicada es 5.1.0-rc7.

### Compatibilidad de las versiones

| Adaptador | Dependencia de `gdUnit4.api` (nuspec) | Con `gdUnit4.api` 5.0.0 estable |
|---|---|---|
| 3.0.0 | 5.0.0 (estable) | Compatible por dependencia (restore no ejecutado con 5.0.0 directo) |
| 3.1.0 | 5.1.0-rc5 (prerelease) | No |
| 3.1.1 | 5.1.0-rc5 (prerelease) | No: `dotnet restore` termina con codigo 1 y `NU1605` (degradacion de gdUnit4.api de 5.1.0-rc5 a 5.0.0) |
| 3.2.0 | 5.1.0-rc6 (prerelease) | No (ver la propuesta de la parte 1) |

Proyecto de prueba (`.tmp/t010b-probe/probe.csproj`, `net10.0`): `Microsoft.NET.Test.Sdk` 18.13.0, `gdUnit4.api` 5.0.0 y `gdUnit4.test.adapter` 3.1.1. Salida en `.tmp/t010b-restore.txt`.

Datos de los nuspec:

- 3.1.1 trae lib para `net8.0` y `net9.0` (no `net10.0`), depende de `GodotSharp` 4.4.0 y ya no arrastra `Microsoft.NET.Test.Sdk`, `coverlet.collector` ni `Godot.SourceGenerators`.
- 3.0.0 si los arrastra (17.14.1, 6.0.4 y 4.4.0).
- El nuspec de 3.1.1 no declara version minima de Godot. La compatibilidad con Godot 4.7.2 no se puede comprobar sin ejecutar.

### Opciones para el humano

1. **Adaptador 3.0.0 con `gdUnit4.api` 5.0.0.** Todo estable. No es 3.1.x, asi que necesita autorizacion del humano. Sin probar con Godot 4.7.2 ni con un test host `net10.0`. El `Godot.SourceGenerators` 4.4.0 transitivo podria chocar con el 4.7.2 de `Godot.NET.Sdk` si compartieran proyecto (en un proyecto de tests aparte no deberia).
2. **Adaptador 3.1.1 (o 3.2.0) con `gdUnit4.api` 5.1.0-rc5 (o rc6), version exacta.** Prerelease, descartado por la decision actual.
3. **Alternativa sin Godot** (parte 1): xUnit en `frontend/tests/` que prueba solo codigo del cliente sin dependencias de Godot. No carga escenas.

Hasta que el humano elija, esta parte queda sin diseño de integracion, sin tests y sin peticion a `@frontend`.

@humano: elegir la opcion 1, 2 o 3 para continuar con T-010 parte 2. Todavia no hay job `frontend-test` que añadir.
