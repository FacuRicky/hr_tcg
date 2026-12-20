# Plan T-002 - Arquitecto: ADR 001 de stack y arquitectura

## Alcance

- Crear `docs/adr/001-stack-y-arquitectura.md` con contexto, opciones consideradas, decision, consecuencias, verificacion y decisiones abiertas.
- Registrar las decisiones ya tomadas con el humano sin reabrirlas: Godot 4.7.2 .NET con C#, .NET SDK 10 con `net10.0`, servidor autoritativo en Godot headless con ENet y RPC (opcion A), las 6 reglas de aislamiento para poder migrar a ASP.NET Core + SignalR (opcion B), cartas como datos JSON, simulacion IA contra IA sin interfaz, tests con xUnit, arte provisional dibujado por codigo y la estructura `backend/`, `frontend/`, `contract/`.
- Proponer como se verifican las reglas en el CI y en la revision.
- Señalar el problema de que cliente y servidor headless sean el mismo proyecto Godot y proponer una alternativa como decision abierta.
- No se toca ningun otro archivo.

## Criterios de exito

- El ADR contiene cada decision listada por el humano en la tarea.
- Cada regla de aislamiento tiene al menos un mecanismo de verificacion (test, chequeo de CI o punto de la rubrica del Revisor).
- Las decisiones abiertas pedidas estan listadas: alojamiento del servidor, mazo inicial generico o por clases, tienda reducida del juego digital, version exacta del SDK y de xUnit, formato concreto del contrato de mensajes.
- No hay versiones inventadas: solo se fijan las que dio el humano (Godot 4.7.2, .NET 10).
- El documento cumple markdownlint con la configuracion del repositorio (revision manual; el CI lo valida).

## Supuestos

- Godot 4.7 .NET acepta un `TargetFramework` superior al minimo (`net10.0`) si el SDK esta instalado. Se verifica al crear el esqueleto (T-008/T-009).
- Un proyecto Godot puede referenciar proyectos C# fuera de su carpeta con `ProjectReference`.
- Las tareas de codigo que crean capas (esqueletos) añadiran los jobs de CI; este ADR solo los describe.

## Vuelta atras

- Es un documento nuevo sin dependencias en codigo: se revierte borrando el archivo en un PR (con la etiqueta `borrado-aprobado`) o con `git revert` del commit.
- Si una decision cambia, se escribe un ADR nuevo que reemplaza a este y se marca este como `reemplazado`.

## Segunda vuelta

- Se registran en el ADR las decisiones cerradas por el humano (DA-01, DA-02, DA-03 y DA-06 resueltas; ENet con DTLS e invitaciones de un solo uso; records locales y API futura en Vercel; lockstep descartado; 2 contra 2 y 4 contra jefe tras el MVP) y se abren DA-08 a DA-11 y las decisiones futuras DF-01 a DF-05.

## Jobs de CI propuestos

El ADR describe los chequeos; los comandos exactos los definen Backend y Tests al crear sus capas. Contrato: el validador y su version se fijan cuando se cierre el formato del contrato (decision abierta DA-05), y entonces se pedira `@humano: añadir job contract-lint`.
