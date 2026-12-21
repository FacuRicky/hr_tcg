# ADR 001 - Stack y arquitectura

- Estado: aceptado (el humano cerro DA-01, DA-02, DA-03, DA-06 y DA-10, mergeo T-002 y T-003 sobre este ADR y fijo el SDK en T-006). Las decisiones que siguen abiertas en la seccion 7 no cambian el stack ni la arquitectura.
- Tarea: T-002. Enmienda: T-007 (seccion 8).
- Autor: agente Arquitecto
- Decisiones tomadas con el humano antes de este ADR; aqui se registran y se definen sus consecuencias.
- Segunda vuelta: el humano cerro DA-01, DA-02, DA-03 y DA-06, y decidio transporte, records y modos siguientes al MVP.
- Enmienda T-007: opcion C para la partida libre (ADR 002), reconexion (DA-09), identidad del jugador (DA-10), ubicacion de la IA basica y nombres de facciones en español. Segunda parte: contrato v1 (DA-05), dueño de los JSON de cartas (DA-07), direccion de la invitacion (DA-11), excepcion del SDK y decisiones futuras DF-06 y DF-07 (seccion 8).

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
| C (descartada para la partida con tiempo; adoptada con cambios para la partida libre, ver ADR 002) | Lockstep P2P: cada cliente ejecuta las reglas con la misma semilla y solo se intercambian intenciones. | Sin servidor ni anfitrion autoritativo. Poco trafico. | Con una sola semilla rompe la informacion oculta: quien tenga la semilla y el estado conoce la mano rival y el orden de los mazos. |

La opcion B debe poder adoptarse despues cambiando solo la capa de red. Las reglas de la seccion 3.3 existen para eso. El motor determinista (regla 1) no impide la opcion C en el futuro si se resuelve la informacion oculta.

**Enmienda T-007.** La partida libre (RF-09b del diseño) usa una variante de la opcion C que resuelve la informacion oculta: cada jugador baraja su mazo con una semilla propia que no sale de su PC, el mercado usa una semilla compartida y se envia el registro del turno con lo revelado, no las intenciones. El detalle esta en `docs/adr/002-sincronizacion-partida-libre.md`. La partida con tiempo, el juego contra la IA y el simulador siguen con la opcion A.

## 3. Decision

### 3.1 Versiones

| Herramienta | Version | Notas |
|---|---|---|
| Godot | 4.7.2 stable, edicion .NET | Godot 4.7 exige .NET 8 como minimo. |
| .NET SDK | 10.0.405 (LTS), fijado en `global.json` en T-006 | Godot 4.8 exigira .NET 10; usar 10 desde ya evita bloquear la subida. `global.json` tiene `rollForward: latestPatch`: **excepcion aceptada** por el humano a la regla de versiones exactas, solo para el SDK (D-62 del diseño). Admite parches posteriores de la banda 10.0.4xx, que corrigen errores y seguridad sin cambiar el lenguaje; los paquetes NuGet y las herramientas siguen con version exacta. |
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

En la partida libre no hay un servidor unico: el servidor de partida local de cada juego es la autoridad sobre el turno de su jugador y el validador del turno del rival. Como se cumple cada regla en ese modo esta en el ADR 002, seccion 3.8.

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
 │ IA basica: recibe la vista filtrada y devuelve una intencion       │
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
| IA basica | `backend/Ai/` | Solo los tipos de DTOs (vista de jugador, jugadas validas, intencion) | No |
| Simulador | `backend/Sim/` | Motor, DTOs, Servidor, IA basica | No |
| Tests | `backend/Tests/` | Motor, DTOs, Servidor, IA basica, xUnit | No |
| Cliente y adaptador de servidor | `frontend/` | DTOs, Servidor (solo el adaptador) | Si |

El "servidor de partida" (`backend/Server/`) contiene toda la logica del servidor que no es transporte: emite y valida invitaciones, recibe una intencion como DTO, la valida con el motor, aplica el cambio, devuelve los eventos y la vista de cada jugador y, al terminar, el resultado de la partida. En `frontend/` solo hay un adaptador fino que traduce ENet/RPC a llamadas a esa libreria. En la opcion B, un hub de SignalR haria lo mismo.

**IA basica (enmienda T-007).** La IA basica (RF-42 y RF-43 del diseño) vive en `backend/Ai/`, fuera del cliente. Recibe la vista filtrada de su jugador y sus jugadas validas, los mismos DTOs que recibe un humano, y devuelve una intencion. No referencia el motor ni el servidor de partida directamente, asi que no puede leer la mano rival ni el orden de los mazos. El servidor de partida la ejecuta como un participante mas en la partida contra la IA, con la conexion en memoria, y el simulador la usa para los dos jugadores a traves del mismo servidor de partida en memoria. Es determinista: con la misma vista y las mismas jugadas validas devuelve siempre la misma intencion. Si el simulador no llega al ritmo de RNF-05 por el filtrado de vistas, se mide antes de cambiar nada.

### 3.5 Alojamiento y modos de ejecucion

Resuelve DA-01 y DA-06.

- **MVP: anfitrion (listen server).** El jugador que crea la partida ejecuta el servidor de partida dentro de su propio juego. Su cliente habla con ese servidor mediante una implementacion en memoria de `IGameConnection`, en el mismo proceso, y recibe solo su vista filtrada, igual que el invitado. El invitado se conecta por ENet con DTLS.
- **Servidor sin pantalla.** El mismo ejecutable arranca con `--headless` y un argumento propio de modo servidor (los nombres exactos de los argumentos los fija Frontend en el esqueleto). En ese modo no hay jugador local: los dos jugadores se conectan por ENet con invitaciones que el servidor muestra por consola. Sirve en el PC del jugador y, mas adelante, en un VPS o en la nube.
- **Mismas reglas en todos los modos.** Anfitrion, `--headless` y un futuro servidor de la opcion B usan el mismo `backend/Server/` y el mismo motor. Cambiar de modo no toca reglas ni DTOs.
- **Ubicacion del codigo (DA-06).** Toda la logica de servidor esta en `backend/Server/`, sin Godot. En `frontend/` solo queda el adaptador de red. Como el anfitrion ejecuta el servidor dentro de su cliente, un solo proyecto Godot hace de cliente y de servidor; eso tambien cumple que las RPC de Godot necesitan las mismas rutas de nodo y firmas en ambos extremos.
- **Confianza.** El anfitrion es autoritativo. Se acepta que, entre amigos, el anfitrion podria hacer trampa modificando su juego (ver su mano rival o alterar el resultado). Por eso los records del MVP no son verificables (seccion 3.11).

### 3.6 Transporte e invitaciones

- **Transporte:** ENet con DTLS, de modo que el trafico entre invitado y anfitrion va cifrado. El servidor usa un certificado propio (autofirmado). Como el cliente valida ese certificado queda abierto (DA-08).
- **Codigo de invitacion:** el anfitrion copia un codigo y lo envia por su cuenta (chat, mensaje). El codigo contiene direccion, puerto, tipo de partida y un token de un solo uso. Formato: `contract/schemas/invitation.schema.json` y `contract/README.md`, seccion 7 (prefijo `HR1.` y JSON canonico en base64url).
- **Direccion de la invitacion (DA-11, resuelta en T-007, parte 2):** el anfitrion escribe o pega la direccion (IP publica o de Tailscale) al crear la partida; el juego no consulta servicios externos. En la partida libre, el invitado puede editar la direccion guardada si cambio (ADR 002, seccion 3.5; D-60 del diseño).
- **Validacion del token en el servidor:**
  - El token se genera con un generador criptografico en `backend/Server/`, nunca en el motor.
  - El primer mensaje del invitado, ya dentro de DTLS, es una peticion de union con el token. El servidor no acepta ninguna intencion antes de validarlo.
  - Un token valido se marca como usado al aceptarse; un segundo uso se rechaza.
  - El servidor cierra la conexion si el token es invalido o si no llega en 10 segundos, y no acepta mas conexiones que jugadores. Errores: `invalid-token`, `token-already-used`, `join-timeout`, `match-full` y `not-joined` (`contract/README.md`, seccion 6; D-68 del diseño).
- **Credencial de reconexion (DA-09, enmienda T-007):**
  - Al aceptar la union, el servidor entrega al jugador, dentro de DTLS, una credencial de reconexion: un valor aleatorio de 256 bits generado con un generador criptografico en `backend/Server/`.
  - Vale solo para esa partida y ese asiento, y hasta que la partida termina. El servidor guarda solo su huella (SHA-256), no el valor.
  - Para volver, el cliente envia un mensaje "volver a unirse" con la credencial como primer mensaje. Si el asiento esta libre, el servidor lo acepta y le envia su vista; si el asiento ya tiene una conexion activa, la rechaza.
  - La credencial no aparece en los registros (RNF-03). El cliente la guarda en memoria en la partida con tiempo; en la partida libre se guarda en la copia local (ADR 002).
  - En modo `--headless` los dos jugadores reciben su credencial. El anfitrion no la necesita: si cierra el juego, la partida termina (D-25 del diseño).
  - El plazo de espera y el resultado del abandono ya los fijo el humano: pausa de 5 minutos y victoria del conectado por abandono (RF-05 y D-16 del diseño).
- **Requisito del anfitrion:** necesita un puerto UDP accesible desde el invitado: apertura del puerto en el router o una red privada como Tailscale. La direccion la escribe el anfitrion (DA-11, resuelta).
- **Para despues:** enlaces que abren el juego (protocolo propio registrado en Windows) e invitaciones de Steam (GodotSteam). El codigo de invitacion sigue siendo la base; esos mecanismos solo lo transportan.

### 3.7 Informacion oculta

El servidor emite una vista filtrada por jugador: la mano del rival, el orden de los mazos y la semilla del azar no salen del servidor. La semilla solo se guarda en el servidor y en los registros de partida del servidor, para reproducirlas. Los DTOs de `contract/` describen vistas, no el estado interno completo. Esto aplica tambien al cliente del anfitrion: su interfaz recibe la misma vista filtrada que el invitado, aunque el proceso tenga el estado completo en memoria. En la partida libre ningun proceso tiene el estado completo: cada copia local contiene solo la informacion propia y la publica (ADR 002, seccion 3.1).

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
- Los JSON viven en `backend/` porque el motor los carga y los tests los validan. En el MVP los edita el agente Backend (DA-07, resuelta). El esquema esta en `contract/schemas/cards.schema.json` (DA-05, resuelta), con la marca oculta "orden importa" y las cartas solo de prueba.

### 3.10 Simulacion

El motor corre sin interfaz. El simulador de consola juega partidas IA contra IA con semillas y configuraciones dadas (por ejemplo, distintos largos de fila de mercado) y escribe resultados agregados (tasa de victoria por mazo o carta, duracion de partidas). No usa red ni Godot.

### 3.11 Records

- **MVP:** al terminar la partida, el servidor de partida envia el resultado a ambos jugadores. Cada cliente lo guarda localmente en `user://` de Godot.
- **Formato pensado para sincronizar despues.** Un DTO de resultado definido en `backend/Protocol/` y documentado en `contract/schemas/result.schema.json`, con al menos: version del esquema, identificador unico de partida (UUID generado por el servidor de partida, no por el motor), fechas de inicio y fin en UTC, modo, configuracion de la partida, version de los datos de cartas, participantes y equipos, ganador y motivo del final. El identificador evita duplicados cuando los dos jugadores suban el mismo resultado.
- **Identidad del jugador (DA-10, resuelta en la enmienda T-007):** en el primer arranque el juego pide el nombre y genera un UUID (version 4, con el generador del sistema) que guarda en `user://` junto con el nombre (D-14 y RNF-08 del diseño). Ese UUID identifica al jugador en los resultados y en las partidas libres. Lo genera el cliente o `backend/Server/`, nunca `backend/Rules/`. Una cuenta (Steam u otra) se evalua con la API de records.
- **Futuro: API central de records.** Una API HTTP en Vercel con base de datos, elegida por el humano. Recibe los resultados guardados en local y los consolida por identificador de partida.
- **Futuro: resultado firmado (DF-01).** El servidor de partida firma el resultado para que no se pueda inventar. Con el anfitrion como servidor, la firma solo prueba que el resultado salio de ese anfitrion, no que no hizo trampa; solo es fiable con un servidor que no controle ningun jugador. Se reserva desde ya un campo de firma opcional en el DTO de resultado para no romper el formato al agregarla.
- **Vercel no sirve como servidor de partidas.** Sus funciones no mantienen procesos ni conexiones UDP o WebSocket abiertas durante una partida. Para publicar el servidor de partidas en el futuro las opciones son: un VPS, una plataforma de contenedores que admita UDP, o Steam (GodotSteam, con su red y sus invitaciones). Se decide cuando haga falta (DF-02).

### 3.12 Arte provisional

- Las cartas se dibujan por codigo en el cliente: fondo plano segun tipo de carta (campeon, campeon guardia, accion, objeto) y una figura geometrica segun faccion.
- Colores de faccion: Imperio amarillo, Gremio azul, Necros rojo, Salvajes verde, sin faccion gris. Los nombres en español son los de `docs/negocio/nombres-de-cartas.md` (enmienda T-007); los nombres en ingles (Imperial, Guild, Necros, Wild) quedan como identificadores internos en los datos.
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
| 3. Mensajes como DTOs | Test que serializa cada DTO a JSON, lo deserializa y compara (ida y vuelta), incluidos el resultado de partida y la peticion de union. Con el contrato v1 (DA-05): test que valida los ejemplos de `contract/examples/` contra los DTOs, y job `contract-lint` que valida los ejemplos contra los esquemas (`contract/README.md`, seccion 13). | El Revisor compara cada DTO nuevo con `contract/`. |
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
- Si el anfitrion cierra el juego, la partida termina para los dos. El invitado se reconecta con la credencial de reconexion (seccion 3.6).
- La partida libre no tiene anfitrion autoritativo: cada juego guarda su copia y valida el turno del otro (ADR 002). El motor tiene que soportar cartas ocultas del rival desde el diseño del estado.
- Migrar a la opcion B o a un servidor alojado: crear el host nuevo (ASP.NET Core, o el mismo Godot `--headless` en un VPS) que use `backend/Server/` y, en la opcion B, una nueva implementacion de `IGameConnection` en el cliente. Motor, DTOs y escenas no cambian.
- Los modos 2 contra 2 y 4 contra jefe obligan a que el estado y los DTOs soporten N jugadores, equipos y configuracion por jugador desde el principio, aunque el MVP solo use 2. El motor no debe asumir "el rival" como un unico jugador.
- Los cambios de equilibrio (JSON en `backend/` y el largo de la fila en la configuracion) los hace el agente Backend en el MVP (DA-07). Una carpeta de equilibrio con Negocio como dueño queda como decision futura (DF-07).
- El servidor `--headless` incluye el runtime de Godot: ocupa mas memoria y disco que un servidor .NET puro. Aceptable para el MVP.
- La API de records en Vercel sera otro componente con su propio stack, despliegue y secretos. No forma parte del MVP y tendra su propio ADR.

## 7. Decisiones abiertas

| ID | Decision | Opciones o mecanismo | Quien decide | Estado |
|---|---|---|---|---|
| DA-01 | Alojamiento del servidor | Resuelta: anfitrion (listen server) en el MVP; el mismo codigo corre con `--headless` en el PC y en el futuro en VPS o nube. Anfitrion autoritativo, trampa del anfitrion aceptada. Ver 3.5. | Humano | Resuelta |
| DA-02 | Mazo inicial del MVP: generico o con clases | Resuelta: mazo generico igual para los dos (7 Gold, Ruby, Dagger, Shortsword, 50 de vida). Siguiente etapa: 5 clases; el modelo admite mazo, vida y poderes por jugador. Ver 3.8. | Negocio y humano | Resuelta |
| DA-03 | Tienda reducida del juego digital | Resuelta: fila de 5 y mazo de mercado de 80, como el fisico; largo de fila configurable por partida. Ver 3.8. | Negocio y humano | Resuelta |
| DA-04 | Version exacta del .NET SDK y de xUnit | SDK: resuelto en T-006, 10.0.405 en `global.json`. `rollForward: latestPatch` queda como excepcion aceptada a las versiones exactas, solo para el SDK (seccion 3.1, D-62). xUnit: version exacta en el `.csproj` de tests al crear la base de tests (T-010). | Sesion principal (SDK) y Tests (xUnit), registrandolo en un ADR | Abierta en parte (xUnit) |
| DA-05 | Formato concreto del contrato de mensajes | Resuelta en T-007, parte 2: JSON Schema 2020-12 en `contract/`, sobre comun (`protocolVersion`, `type`, `messageId`, `correlationId`), errores con lista cerrada inspirados en RFC 9457, codigo de invitacion, resultado, proyeccion publica y esquema de cartas (D-64 a D-68 del diseño). Validador propuesto en `contract/README.md`, seccion 13; su version exacta la fija la sesion principal al crear el job `contract-lint`. | Arquitecto, con visto bueno del humano | Resuelta (falta el job) |
| DA-06 | Ubicacion del servidor headless | Resuelta: logica en `backend/Server/`, adaptador fino en `frontend/`, un solo proyecto Godot hace de cliente y servidor. Ver seccion 4. | Humano | Resuelta |
| DA-07 | Dueño de los JSON de cartas | Resuelta en T-007, parte 2: en el MVP los edita el agente Backend, en `backend/` (D-61). La carpeta de equilibrio con Negocio como dueño queda como DF-07. | Humano | Resuelta |
| DA-08 | Como valida el invitado el certificado DTLS del anfitrion | (a) La invitacion incluye el certificado autofirmado del anfitrion y el cliente lo usa como unica cadena de confianza: autentica al anfitrion, pero el codigo crece a 1 o 2 KB. (b) El cliente no valida el certificado: cifra, pero queda expuesto a un intermediario activo. (c) Certificado estable del anfitrion guardado en `user://` y confiado en el primer uso. Recomendacion del Arquitecto: (a). Se confirma en el esqueleto que la API de DTLS de Godot 4.7.2 lo permite. | Arquitecto, con visto bueno del humano | Abierta |
| DA-09 | Reconexion del invitado | Resuelta en la enmienda T-007: credencial de reconexion por partida y asiento, entregada al aceptar la union (seccion 3.6). Plazo y resultado del abandono: RF-05 y D-16 del diseño. | Arquitecto (mecanismo) y Negocio (plazo y resultado del abandono) | Resuelta |
| DA-10 | Identidad del jugador para records | Resuelta en la enmienda T-007 con D-14 y RNF-08 del diseño: UUID generado en el primer arranque y guardado en `user://` con el nombre (seccion 3.11). Una cuenta (Steam u otra) se evalua mas adelante. | Humano | Resuelta |
| DA-11 | Direccion que va en la invitacion | Resuelta en T-007, parte 2: el anfitrion la escribe o la pega (IP publica o de Tailscale); en la partida libre el invitado puede editar la guardada si cambio (seccion 3.6, D-60). | Humano | Resuelta |
| DA-12 | Palabra clave `$schema` en los esquemas del contrato | Los archivos de `contract/schemas/` no la llevan porque la herramienta de escritura del agente bloquea archivos que apuntan a un esquema remoto; el dialecto 2020-12 lo fija el validador. Opciones: dejarlo asi, o que el humano (o el Arquitecto en modo Autopilot) agregue `"$schema": "https://json-schema.org/draft/2020-12/schema"` a cada archivo. No cambia lo que se valida. | Humano | Abierta |

### Decisiones futuras registradas

| ID | Decision | Detalle |
|---|---|---|
| DF-01 | Firma del resultado de partida | El servidor de partida firma el resultado para que no se pueda inventar. Solo es fiable con un servidor que no controle ningun jugador. Campo de firma reservado desde el MVP (seccion 3.11). |
| DF-02 | Publicacion del servidor de partidas | VPS, plataforma de contenedores con UDP o Steam (GodotSteam). Vercel queda descartado para esto. |
| DF-03 | API central de records | API HTTP en Vercel con base de datos. Requiere su propio ADR (stack, base de datos, autenticacion, secretos). |
| DF-04 | Union sin codigo manual | Enlaces que abren el juego (protocolo propio en Windows) e invitaciones de Steam. |
| DF-05 | Lockstep P2P | Para la partida con tiempo sigue descartado por la informacion oculta (opcion C). La partida libre usa una variante con semillas separadas (ADR 002). |
| DF-06 | Firma digital de los turnos de la partida libre | Descartada para el MVP por el humano (D-63): entre amigos no aporta, y la firma prueba quien envia un turno, no que el turno sea honesto. Si se retoma, ECDSA viene incluido en .NET (`System.Security.Cryptography`), sin dependencias nuevas. |
| DF-07 | Carpeta de datos de equilibrio con Negocio como dueño | Mover los JSON de cartas (o sus valores de equilibrio) a una carpeta propia con Negocio como dueño. Requiere ajustar `pr-rutas` y los permisos de `.kiro/agents/`, que son archivos de gobierno. |

## 8. Enmienda T-007

Cambios respecto de la version aceptada en T-002, a pedido de la revision de T-003 (`docs/03-tareas.md`, seccion 4) y de las decisiones del humano en T-005:

| Tema | Cambio | Seccion |
|---|---|---|
| Opcion C | Deja de estar descartada para la partida libre, en la variante del ADR 002. Sigue descartada para la partida con tiempo. | 2.2, 3.3, DF-05 |
| DA-09 | Resuelta: credencial de reconexion por partida y asiento. | 3.6, 7 |
| DA-10 | Resuelta: UUID local generado en el primer arranque. | 3.11, 7 |
| IA basica | Vive en `backend/Ai/`, fuera del cliente; recibe la vista filtrada y las jugadas validas; la usan el servidor de partida y el simulador. | 3.4 |
| Facciones | Nombres en español: Imperio, Gremio, Necros, Salvajes. | 3.12 |
| DA-04 | Parte del SDK resuelta en T-006. | 3.1, 7 |
| Estado | Aceptado. | Encabezado |

Segunda parte de la enmienda (T-007, parte 2), con las decisiones del humano sobre las abiertas:

| Tema | Cambio | Seccion |
|---|---|---|
| DA-05 | Resuelta: contrato v1 en JSON Schema 2020-12 (`contract/`). Falta el job `contract-lint`. | 3.6, 3.9, 3.11, 7 |
| DA-07 | Resuelta: los JSON de cartas los edita Backend en el MVP; carpeta de equilibrio como DF-07. | 3.9, 6, 7 |
| DA-11 | Resuelta: el anfitrion escribe la direccion; en la partida libre el invitado la puede editar. | 3.6, 7 |
| SDK | `rollForward: latestPatch` como excepcion aceptada a las versiones exactas. | 3.1, 7 |
| Union | Plazo de 10 segundos para el primer mensaje y lista de errores en el contrato. | 3.6 |
| DA-12 | Nueva, abierta: `$schema` en los esquemas del contrato. | 7 |
| DF-06, DF-07 | Nuevas decisiones futuras: firma de turnos de la partida libre y carpeta de equilibrio. | 7 |
