# ADR 001 - Stack y arquitectura

- Estado: propuesto
- Tarea: T-002
- Autor: agente Arquitecto
- Decisiones tomadas con el humano antes de este ADR; aqui se registran y se definen sus consecuencias.
- Segunda vuelta: el humano cerro DA-01, DA-02, DA-03 y DA-06, y decidio transporte, records y modos siguientes al MVP.

## 1. Contexto

El proyecto es un clon de Hero Realms (juego de cartas de construccion de mazo) que despues se va a equilibrar y extender. El dominio esta descrito en `docs/negocio/hero-realms-referencia.md` y `docs/negocio/hero-realms-digital-vs-fisico.md`.

- MVP: el juego digital de Steam en 1 contra 1, en linea, entre dos humanos.
- Despues del MVP, en este orden: 2 contra 2 y 4 contra jefe. El modo de 4 jugadores todos contra todos no es prioridad.
- Siguiente etapa del contenido: 5 clases, cada una con su mazo inicial, vida inicial y poderes propios.
- Objetivo de equilibrio: simular miles de partidas IA contra IA sin interfaz y cambiar valores de cartas sin tocar codigo.
- El multijugador existe desde el principio, asi que las reglas no pueden depender de quien las ejecuta (cliente, servidor o simulador).
- Se quiere poder cambiar la tecnologia de red y el lugar donde corre el servidor mas adelante sin reescribir reglas.

## 2. Opciones consideradas

### 2.1 Motor y lenguaje

Decidido con el humano: Godot 4.7.2 stable, edicion .NET, con C#. No se evaluaron otras opciones en este ADR.

### 2.2 Arquitectura de red

| Opcion | Descripcion | A favor | En contra |
|---|---|---|---|
| A (elegida) | Todo en Godot. El servidor autoritativo corre dentro del juego del jugador que crea la partida (anfitrion, listen server) o como el mismo proyecto Godot ejecutado con `--headless`. Transporte ENet con DTLS y RPC de Godot. | Un solo stack y un solo lenguaje. ENet, DTLS y RPC vienen incluidos en Godot. Sin coste de alojamiento en el MVP. | Las RPC de Godot exigen que cliente y servidor compartan rutas de nodos y firmas de metodos. El anfitrion puede hacer trampa modificando su juego. El anfitrion necesita un puerto accesible. |
| B (descartada por ahora) | Servidor ASP.NET Core con SignalR; el cliente Godot se conecta por WebSocket. | Ecosistema de servidor maduro (alojamiento, logs, autenticacion, escalado). El servidor no depende de Godot. | Dos stacks de ejecucion desde el dia uno. Mas trabajo antes de tener una partida jugable. Exige un servidor alojado aparte. |
| C (descartada por ahora) | Lockstep P2P: cada cliente ejecuta las reglas con la misma semilla y solo se intercambian intenciones. | Sin servidor ni anfitrion autoritativo. Poco trafico. | Rompe la informacion oculta: quien tenga la semilla y el estado conoce la mano rival y el orden de los mazos. |

La opcion B debe poder adoptarse despues cambiando solo la capa de red. Las reglas de la seccion 3.3 existen para eso. El motor determinista (regla 1) no impide la opcion C en el futuro si se resuelve la informacion oculta.

## 3. Decision

### 3.1 Versiones

| Herramienta | Version | Notas |
|---|---|---|
| Godot | 4.7.2 stable, edicion .NET | Godot 4.7 exige .NET 8 como minimo. |
| .NET SDK | 10 (LTS), parche exacto abierto (DA-04) | Godot 4.8 exigira .NET 10; usar 10 desde ya evita bloquear la subida. Se fija con `global.json` en la raiz al instalar. |
| Target framework | `net10.0` | En todos los proyectos C#, incluido el proyecto Godot. |
| xUnit | Abierta (DA-04) | Se fija con version exacta en el `.csproj` de tests al crear la base de tests. |
| Transporte de red | ENet con DTLS, incluidos en Godot 4.7.2 | Sin dependencias externas. |

Ninguna herramienta se referencia como `latest`. Las versiones de paquetes NuGet se fijan exactas (sin rangos ni comodines).

### 3.2 Plataforma

PC, Windows primero. Godot 4 con C# no exporta a web, asi que la version web queda fuera. Linux y macOS no se descartan pero no se prueban en el MVP. Un servidor futuro en VPS o en la nube probablemente sea Linux: la exportacion headless para Linux se prueba cuando se decida ese alojamiento.

### 3.3 Reglas de aislamiento (obligatorias desde el principio)

Estas reglas hacen que cambiar donde corre el servidor (anfitrion, `--headless`, VPS) o migrar de la opcion A a la B solo cambie la capa de red.

1. **Motor de reglas sin Godot.** Un proyecto C# propio (`.csproj`) sin ninguna dependencia de Godot: sin `using Godot`, sin referencia a `GodotSharp` ni a `Godot.NET.Sdk`. Contiene las definiciones de cartas, el estado de partida, el calculo de jugadas validas y el azar con semilla. Misma configuracion de partida, mismo estado inicial, misma semilla y mismas intenciones producen siempre el mismo resultado.
2. **Servidor autoritativo.** El cliente solo envia intenciones (jugar carta, comprar, atacar, terminar turno, elegir objetivo, etc.). El servidor las valida con el motor y emite estado o eventos. Ninguna regla se calcula en el cliente; el cliente puede mostrar las jugadas validas que le envia el servidor, pero no las deduce. Esto vale tambien para el cliente del anfitrion.
3. **Mensajes como DTOs.** Los mensajes de red son DTOs simples serializables a JSON y documentados en `contract/`. No se envian nodos de Godot, `Variant` ni objetos internos del motor.
4. **Red detras de una interfaz.** El cliente habla con el servidor solo a traves de una interfaz (por ejemplo `IGameConnection`). Las RPC de Godot (`[Rpc]`, `Rpc(...)`, `RpcId(...)`) solo aparecen dentro de su implementacion.
5. **Estado serializable.** El estado de partida completo se puede guardar y restaurar, para reconexion y para un futuro deshacer.
6. **Sin sincronizacion automatica.** No se usan `MultiplayerSynchronizer` ni `MultiplayerSpawner` para el estado de reglas.

### 3.4 Componentes

```text
                       contract/ (DTOs de mensajes, JSON)
                                   │
 ┌──────────── frontend/ (proyecto Godot: cliente y servidor) ───┐
 │ Presentacion (escenas, arte provisional)                      │
 │ Cliente: IGameConnection                                      │
 │   ├─ EnetGameConnection (jugador invitado) ───────────────────┼──► ENet + DTLS / RPC
 │   └─ InMemoryGameConnection (cliente del anfitrion)           │
 │ Adaptador de servidor (anfitrion o --headless) ───────────────┼──┐
 │ Records locales en user://                                    │  │
 └───────────────────────────────────────────────────────────────┘  │
                                                                    ▼
 ┌──────────── backend/ (C# puro, sin Godot) ─────────────────────────┐
 │ Motor de reglas: cartas, estado, jugadas, azar, configuracion      │
 │ Servidor de partida: sesiones, invitaciones, validacion, eventos,  │
 │   vistas por jugador, resultado final                              │
 │ Simulador: IA contra IA por consola                                │
 │ Tests (xUnit)                                                      │
 │ Datos de cartas (JSON)                                             │
 └────────────────────────────────────────────────────────────────────┘
```

Nombres de proyecto propuestos (los fija Backend en el esqueleto):

| Proyecto | Carpeta | Depende de | Godot |
|---|---|---|---|
| Motor de reglas | `backend/Rules/` | nada externo salvo la libreria estandar | No |
| DTOs de mensajes | `backend/Protocol/` | Motor de reglas | No |
| Servidor de partida | `backend/Server/` | Motor, DTOs | No |
| Simulador | `backend/Sim/` | Motor | No |
| Tests | `backend/Tests/` | Motor, DTOs, Servidor, xUnit | No |
| Cliente y adaptador de servidor | `frontend/` | DTOs, Servidor (solo el adaptador) | Si |

El "servidor de partida" (`backend/Server/`) contiene toda la logica del servidor que no es transporte: emite y valida invitaciones, recibe una intencion como DTO, la valida con el motor, aplica el cambio, devuelve los eventos y la vista de cada jugador y, al terminar, el resultado de la partida. En `frontend/` solo hay un adaptador fino que traduce ENet/RPC a llamadas a esa libreria. En la opcion B, un hub de SignalR haria lo mismo.

### 3.5 Alojamiento y modos de ejecucion

Resuelve DA-01 y DA-06.

- **MVP: anfitrion (listen server).** El jugador que crea la partida ejecuta el servidor de partida dentro de su propio juego. Su cliente habla con ese servidor mediante una implementacion en memoria de `IGameConnection`, en el mismo proceso, y recibe solo su vista filtrada, igual que el invitado. El invitado se conecta por ENet con DTLS.
- **Servidor sin pantalla.** El mismo ejecutable arranca con `--headless` y un argumento propio de modo servidor (los nombres exactos de los argumentos los fija Frontend en el esqueleto). En ese modo no hay jugador local: los dos jugadores se conectan por ENet con invitaciones que el servidor muestra por consola. Sirve en el PC del jugador y, mas adelante, en un VPS o en la nube.
- **Mismas reglas en todos los modos.** Anfitrion, `--headless` y un futuro servidor de la opcion B usan el mismo `backend/Server/` y el mismo motor. Cambiar de modo no toca reglas ni DTOs.
- **Ubicacion del codigo (DA-06).** Toda la logica de servidor esta en `backend/Server/`, sin Godot. En `frontend/` solo queda el adaptador de red. Como el anfitrion ejecuta el servidor dentro de su cliente, un solo proyecto Godot hace de cliente y de servidor; eso tambien cumple que las RPC de Godot necesitan las mismas rutas de nodo y firmas en ambos extremos.
- **Confianza.** El anfitrion es autoritativo. Se acepta que, entre amigos, el anfitrion podria hacer trampa modificando su juego (ver su mano rival o alterar el resultado). Por eso los records del MVP no son verificables (seccion 3.11).

### 3.6 Transporte e invitaciones

- **Transporte:** ENet con DTLS, de modo que el trafico entre invitado y anfitrion va cifrado. El servidor usa un certificado propio (autofirmado). Como el cliente valida ese certificado queda abierto (DA-08).
- **Codigo de invitacion:** el anfitrion copia un codigo y lo envia por su cuenta (chat, mensaje). El codigo contiene direccion, puerto y un token de un solo uso. Su formato exacto se documenta en `contract/` (parte de DA-05).
- **Validacion del token en el servidor:**
  - El token se genera con un generador criptografico en `backend/Server/`, nunca en el motor.
  - El primer mensaje del invitado, ya dentro de DTLS, es una peticion de union con el token. El servidor no acepta ninguna intencion antes de validarlo.
  - Un token valido se marca como usado al aceptarse; un segundo uso se rechaza.
  - El servidor cierra la conexion si el token es invalido o si no llega en un plazo fijo, y no acepta mas conexiones que jugadores. El plazo y los errores se fijan en el contrato.
- **Requisito del anfitrion:** necesita un puerto UDP accesible desde el invitado: apertura del puerto en el router o una red privada como Tailscale. Como obtiene la direccion que va en la invitacion queda abierto (DA-11).
- **Para despues:** enlaces que abren el juego (protocolo propio registrado en Windows) e invitaciones de Steam (GodotSteam). El codigo de invitacion sigue siendo la base; esos mecanismos solo lo transportan.

### 3.7 Informacion oculta

El servidor emite una vista filtrada por jugador: la mano del rival, el orden de los mazos y la semilla del azar no salen del servidor. La semilla solo se guarda en el servidor y en los registros de partida del servidor, para reproducirlas. Los DTOs de `contract/` describen vistas, no el estado interno completo. Esto aplica tambien al cliente del anfitrion: su interfaz recibe la misma vista filtrada que el invitado, aunque el proceso tenga el estado completo en memoria.

### 3.8 Configuracion de partida y jugadores

Resuelve DA-02 y DA-03.

- La partida se crea con una configuracion que el motor recibe como entrada y que forma parte del estado serializado. Es publica: ambos jugadores la reciben.
- **Tienda (DA-03):** fila de mercado de 5 cartas y mazo de mercado de 80 cartas, como el juego fisico. El largo de la fila es un parametro de la configuracion (valor por defecto 5), para probar otros valores al equilibrar. El motor rechaza valores menores que 1.
- **Mazo inicial (DA-02):** en el MVP, el mismo mazo generico para los dos jugadores: 7 Gold, 1 Ruby, 1 Dagger, 1 Shortsword, con 50 de vida.
- **Por jugador desde el principio:** la configuracion define para cada jugador su mazo inicial, su vida inicial y su lista de poderes. En el MVP los dos jugadores tienen los mismos valores y la lista de poderes esta vacia. Las 5 clases de la siguiente etapa se agregan como datos (JSON de clase con mazo, vida y poderes), sin cambiar el modelo.
- Los poderes de clase usan el mismo sistema de disparadores, selectores y efectos de las cartas (seccion 3.9). El esquema concreto queda para cuando se diseñen las clases.
- **Jugadores y equipos:** el estado y los DTOs soportan N jugadores agrupados en equipos aunque el MVP use 2 jugadores en 2 equipos. El orden de prioridad de los modos siguientes es 2 contra 2 y despues 4 contra jefe; el jefe es un participante con mazo, vida y poderes propios, lo que ya cubre el modelo por jugador.

### 3.9 Cartas como datos

- Cada carta se define en JSON: coste, faccion, tipo (campeon, campeon guardia, accion, objeto), defensa y sus habilidades.
- Las habilidades usan un sistema de efectos con tres piezas, inspirado en el juego original:
  - **Disparadores:** cuando se activa la habilidad (al jugar, aliado de faccion, sacrificio, al expender un campeon, inicio de turno, etc.).
  - **Selectores:** sobre que actua (el jugador, el rival, campeones en juego, cartas de la tienda, cartas en la mano o el descarte, etc.).
  - **Efectos:** que hace (ganar oro, combate o salud, robar, descartar, aturdir, preparar, adquirir, poner en el mazo, etc.).
- El motor carga los JSON al iniciar. Cambiar un valor de equilibrio es editar un JSON, sin recompilar.
- Los JSON viven en `backend/` porque el motor los carga y los tests los validan. El esquema concreto lo define el Arquitecto en una tarea posterior (lo incluye la decision abierta DA-05).

### 3.10 Simulacion

El motor corre sin interfaz. El simulador de consola juega partidas IA contra IA con semillas y configuraciones dadas (por ejemplo, distintos largos de fila de mercado) y escribe resultados agregados (tasa de victoria por mazo o carta, duracion de partidas). No usa red ni Godot.

### 3.11 Records

- **MVP:** al terminar la partida, el servidor de partida envia el resultado a ambos jugadores. Cada cliente lo guarda localmente en `user://` de Godot.
- **Formato pensado para sincronizar despues.** Un DTO de resultado definido en `backend/Protocol/` y documentado en `contract/`, con al menos: version del esquema, identificador unico de partida (UUID generado por el servidor de partida, no por el motor), fechas de inicio y fin en UTC, modo, configuracion de la partida, version de los datos de cartas, participantes y equipos, ganador y motivo del final. El identificador evita duplicados cuando los dos jugadores suban el mismo resultado.
- **Identidad del jugador:** para sincronizar hace falta un identificador estable de jugador; queda abierto (DA-10).
- **Futuro: API central de records.** Una API HTTP en Vercel con base de datos, elegida por el humano. Recibe los resultados guardados en local y los consolida por identificador de partida.
- **Futuro: resultado firmado (DF-01).** El servidor de partida firma el resultado para que no se pueda inventar. Con el anfitrion como servidor, la firma solo prueba que el resultado salio de ese anfitrion, no que no hizo trampa; solo es fiable con un servidor que no controle ningun jugador. Se reserva desde ya un campo de firma opcional en el DTO de resultado para no romper el formato al agregarla.
- **Vercel no sirve como servidor de partidas.** Sus funciones no mantienen procesos ni conexiones UDP o WebSocket abiertas durante una partida. Para publicar el servidor de partidas en el futuro las opciones son: un VPS, una plataforma de contenedores que admita UDP, o Steam (GodotSteam, con su red y sus invitaciones). Se decide cuando haga falta (DF-02).

### 3.12 Arte provisional

- Las cartas se dibujan por codigo en el cliente: fondo plano segun tipo de carta (campeon, campeon guardia, accion, objeto) y una figura geometrica segun faccion.
- Colores de faccion: Imperial amarillo, Guild azul, Necros rojo, Wild verde, sin faccion gris.
- Una capa de presentacion separada (por ejemplo `ICardRenderer`) recibe los datos de la carta y produce el nodo visual. Cambiar al arte real es cambiar esa implementacion, sin tocar escenas de juego ni logica.
- Los colores y formas exactos los elige Frontend en el esqueleto.

### 3.13 Estructura del repositorio

- `backend/`: motor de reglas, DTOs, servidor de partida, simulador, tests y datos de cartas.
- `frontend/`: proyecto Godot con el cliente, el adaptador de servidor (anfitrion y `--headless`) y el guardado local de records.
- `contract/`: documentacion de los mensajes (DTOs) entre cliente y servidor, del codigo de invitacion y del resultado de partida.
- `global.json` en la raiz fija el SDK para todos los proyectos. Es un archivo fuera de las rutas de los agentes: lo crea la sesion principal (ver DA-04).

## 4. Ubicacion del servidor (resuelto, DA-06)

**Problema.** Si el servidor es el mismo proyecto Godot que el cliente, el ejecutable del servidor vive en `frontend/`. Eso choca con la regla de que `backend/` contiene el servidor y con las rutas del check `pr-rutas`: un cambio de logica de servidor dentro del proyecto Godot tendria que ir en una rama `-frontend`. Con el anfitrion como servidor, ademas, el servidor corre necesariamente dentro del cliente.

**Decision.** Toda la logica del servidor esta en la libreria C# pura `backend/Server/` (secciones 3.4 y 3.5). En `frontend/` solo queda un adaptador fino que traduce ENet/RPC a esa libreria. Un cambio de reglas o de logica de servidor va en una rama `-backend`; solo los cambios de transporte van en `-frontend`.

**Alternativa descartada.** Un segundo proyecto Godot minimo en `backend/ServerHost/`, solo para el servidor headless. Separaba del todo las capas por carpeta, pero obligaba a mantener en dos proyectos Godot las mismas rutas de nodo y firmas RPC, y no sirve para el anfitrion, que ejecuta el servidor dentro de su cliente. Si el adaptador de `frontend/` crece con logica que no es transporte, esa logica se mueve a `backend/Server/`.

## 5. Verificacion de las reglas

| Regla | Chequeo automatico propuesto | Revision humana o del Revisor |
|---|---|---|
| 1. Motor sin Godot | Test xUnit que recorre `GetReferencedAssemblies()` de los ensamblados de `backend/` y falla si alguno empieza por `Godot`. Chequeo de CI que falla si encuentra `using Godot`, `GodotSharp` o `Godot.NET.Sdk` en `backend/**`. Compilar `backend/` en un runner sin Godot instalado: si compila, no depende de Godot. | El Revisor confirma que los `.csproj` de `backend/` no tienen referencias nuevas sin justificar. |
| 1. Determinismo | Test: misma configuracion, misma semilla y misma lista de intenciones producen el mismo estado final (comparado por su JSON serializado o un hash). Chequeo de CI que falla si aparece `System.Random` sin semilla, `Guid.NewGuid`, `DateTime.Now` o `Environment.TickCount` en `backend/Rules/`. El chequeo no aplica a `backend/Server/`, que si genera tokens e identificadores de partida. | El Revisor busca iteraciones sobre colecciones sin orden definido (por ejemplo `HashSet` o `Dictionary`) que afecten al resultado. |
| 2. Servidor autoritativo | Tests del servidor de partida: una intencion invalida (comprar sin oro, atacar a un jugador con guardia en juego, actuar fuera de turno) se rechaza y no cambia el estado. Chequeo de CI que falla si el proyecto Godot referencia directamente el motor de reglas para calcular jugadas (solo puede referenciar DTOs y el servidor de partida). | El Revisor comprueba que el cliente, incluido el del anfitrion, no calcula costes, daño ni jugadas validas. |
| 3. Mensajes como DTOs | Test que serializa cada DTO a JSON, lo deserializa y compara (ida y vuelta), incluidos el resultado de partida y la peticion de union. Cuando exista el formato del contrato (DA-05): test que valida ejemplos de `contract/` contra los DTOs, y job `contract-lint`. | El Revisor compara cada DTO nuevo con `contract/`. |
| 4. Red detras de una interfaz | Chequeo de CI que falla si aparece `[Rpc`, `.Rpc(`, `RpcId(` o `MultiplayerPeer` en `frontend/**` fuera de la carpeta de la implementacion de red. | El Revisor confirma que las escenas solo usan la interfaz. |
| 5. Estado serializable | Test: jugar una partida hasta la mitad, serializar, restaurar y seguir con las mismas intenciones da el mismo resultado que sin interrumpir. | El Revisor comprueba que los campos nuevos del estado se serializan. |
| 6. Sin sincronizacion automatica | Chequeo de CI que falla si aparece `MultiplayerSynchronizer` o `MultiplayerSpawner` en archivos `.tscn`, `.tres` o `.cs` de `frontend/`. | El Revisor lo confirma en el diff. |
| Invitaciones | Tests del servidor de partida: un token valido se acepta una sola vez; un segundo uso, un token inventado o la falta de token se rechazan; ninguna intencion se acepta antes de la union. | El Revisor confirma que el token no aparece en logs. |
| Vista del anfitrion | Test: la vista que recibe el cliente en memoria del anfitrion no contiene la mano rival, el orden de los mazos ni la semilla. | El Revisor confirma que la interfaz del anfitrion no lee el estado del servidor directamente. |

Los chequeos de texto pueden ir en un script de `scripts/ci/` o como tests. Como `scripts/ci/` y `.github/` son archivos de gobierno, Backend, Frontend y Tests escriben los comandos en sus planes y el humano pide el job a la sesion principal (seccion 11 del pipeline). Propuesta para la rubrica del Revisor: añadir una fila "Aislamiento" que pregunte por estas reglas; tambien es un cambio de gobierno y lo decide el humano.

## 6. Consecuencias

- Sin version web. Si alguna vez se quiere web, haria falta GDScript o una version de Godot con C# en web.
- El motor, el servidor de partida y el simulador se prueban con `dotnet test` sin Godot. Los jobs de CI de `backend/` no necesitan instalar Godot.
- El job de `frontend/` necesita Godot 4.7.2 .NET en el runner (imagen o descarga con version fija) para compilar y exportar.
- Cada intencion pasa por el servidor de partida, incluso la del anfitrion o en partidas locales y contra la IA, que usan la implementacion en memoria de `IGameConnection`.
- El anfitrion necesita un puerto UDP accesible: abrirlo en el router o usar Tailscale. Sin eso el invitado no puede conectarse. El invitado conoce la direccion del anfitrion porque va en la invitacion.
- El anfitrion puede hacer trampa modificando su juego. Aceptado para partidas entre amigos; los records del MVP no son verificables.
- Si el anfitrion cierra el juego, la partida termina para los dos. La reconexion del invitado depende de DA-09.
- Migrar a la opcion B o a un servidor alojado: crear el host nuevo (ASP.NET Core, o el mismo Godot `--headless` en un VPS) que use `backend/Server/` y, en la opcion B, una nueva implementacion de `IGameConnection` en el cliente. Motor, DTOs y escenas no cambian.
- Los modos 2 contra 2 y 4 contra jefe obligan a que el estado y los DTOs soporten N jugadores, equipos y configuracion por jugador desde el principio, aunque el MVP solo use 2. El motor no debe asumir "el rival" como un unico jugador.
- Los cambios de equilibrio (JSON en `backend/` y el largo de la fila en la configuracion) los hace el agente Backend, o Negocio si se le dan esas rutas. Ver DA-07.
- El servidor `--headless` incluye el runtime de Godot: ocupa mas memoria y disco que un servidor .NET puro. Aceptable para el MVP.
- La API de records en Vercel sera otro componente con su propio stack, despliegue y secretos. No forma parte del MVP y tendra su propio ADR.

## 7. Decisiones abiertas

| ID | Decision | Opciones o mecanismo | Quien decide | Estado |
|---|---|---|---|---|
| DA-01 | Alojamiento del servidor | Resuelta: anfitrion (listen server) en el MVP; el mismo codigo corre con `--headless` en el PC y en el futuro en VPS o nube. Anfitrion autoritativo, trampa del anfitrion aceptada. Ver 3.5. | Humano | Resuelta |
| DA-02 | Mazo inicial del MVP: generico o con clases | Resuelta: mazo generico igual para los dos (7 Gold, Ruby, Dagger, Shortsword, 50 de vida). Siguiente etapa: 5 clases; el modelo admite mazo, vida y poderes por jugador. Ver 3.8. | Negocio y humano | Resuelta |
| DA-03 | Tienda reducida del juego digital | Resuelta: fila de 5 y mazo de mercado de 80, como el fisico; largo de fila configurable por partida. Ver 3.8. | Negocio y humano | Resuelta |
| DA-04 | Version exacta del .NET SDK y de xUnit | SDK: version de parche de .NET 10 fijada en `global.json` con `rollForward` restringido al instalar. xUnit: version exacta en el `.csproj` de tests al crear la base de tests. | Sesion principal (SDK) y Tests (xUnit), registrandolo en un ADR | Abierta |
| DA-05 | Formato concreto del contrato de mensajes | Por ejemplo AsyncAPI o JSON Schema por mensaje, sobre de mensaje (tipo, version, id de correlacion), formato de errores y versionado. Al cerrarse se fija el validador con version exacta y se pide el job `contract-lint`. Incluye el esquema de los JSON de cartas, el formato del codigo de invitacion y el DTO de resultado de partida. | Arquitecto, con visto bueno del humano | Abierta |
| DA-06 | Ubicacion del servidor headless | Resuelta: logica en `backend/Server/`, adaptador fino en `frontend/`, un solo proyecto Godot hace de cliente y servidor. Ver seccion 4. | Humano | Resuelta |
| DA-07 | Dueño de los JSON de cartas | Backend (por defecto, viven en `backend/`) o una carpeta propia de datos con Negocio como dueño para los cambios de equilibrio. Requiere ajustar `pr-rutas` si cambia. | Humano | Abierta |
| DA-08 | Como valida el invitado el certificado DTLS del anfitrion | (a) La invitacion incluye el certificado autofirmado del anfitrion y el cliente lo usa como unica cadena de confianza: autentica al anfitrion, pero el codigo crece a 1 o 2 KB. (b) El cliente no valida el certificado: cifra, pero queda expuesto a un intermediario activo. (c) Certificado estable del anfitrion guardado en `user://` y confiado en el primer uso. Recomendacion del Arquitecto: (a). Se confirma en el esqueleto que la API de DTLS de Godot 4.7.2 lo permite. | Arquitecto, con visto bueno del humano | Abierta |
| DA-09 | Reconexion del invitado | El token de invitacion es de un solo uso, asi que reconectar necesita otra credencial: por ejemplo, un token de sesion que el servidor entrega al aceptar la union y que vale solo para esa partida y ese jugador. Tambien: cuanto tiempo espera el servidor antes de dar la partida por abandonada. | Arquitecto (mecanismo) y Negocio (plazo y resultado del abandono) | Abierta |
| DA-10 | Identidad del jugador para records | Para sincronizar con la API futura hace falta un identificador estable: por ejemplo, un UUID generado en el primer arranque y guardado en `user://` con un nombre visible, o una cuenta (Steam u otra) mas adelante. | Humano | Abierta |
| DA-11 | Direccion que va en la invitacion | El anfitrion la escribe a mano (IP publica o de Tailscale), el juego lista las direcciones locales para elegir, o se consulta la IP publica a un servicio externo (agrega una dependencia de red). | Humano | Abierta |

### Decisiones futuras registradas

| ID | Decision | Detalle |
|---|---|---|
| DF-01 | Firma del resultado de partida | El servidor de partida firma el resultado para que no se pueda inventar. Solo es fiable con un servidor que no controle ningun jugador. Campo de firma reservado desde el MVP (seccion 3.11). |
| DF-02 | Publicacion del servidor de partidas | VPS, plataforma de contenedores con UDP o Steam (GodotSteam). Vercel queda descartado para esto. |
| DF-03 | API central de records | API HTTP en Vercel con base de datos. Requiere su propio ADR (stack, base de datos, autenticacion, secretos). |
| DF-04 | Union sin codigo manual | Enlaces que abren el juego (protocolo propio en Windows) e invitaciones de Steam. |
| DF-05 | Lockstep P2P | Descartado por ahora por la informacion oculta (opcion C). El motor determinista no lo impide. |
