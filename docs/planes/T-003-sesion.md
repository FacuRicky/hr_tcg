# T-003 - Documento de diseño de la solución (sesión principal)

Rama: `docs/T-003-diseno-solucion` (sin sufijo).

## Alcance

- `docs/02-diseno-solucion.md`: visión, requisitos RF, reglas DR, requisitos no funcionales, casos límite, arquitectura, modelo de datos, mensajes, estrategia de tests, decisiones y backlog.
- `docs/03-tareas.md`: estado de T-003.

## Criterios de éxito

- Cada decisión ya tomada con el humano o en el ADR 001 aparece en la sección 10.1 o en un RF o DR.
- Lo que falta decidir aparece como DO-NN con opciones y responsable.
- Los RF y DR son verificables y sirven de base para los criterios de aceptación de T-005.
- markdownlint sin errores.

## Supuestos

- El humano revisa el borrador antes del PR y cierra o mantiene abiertas las DO-NN.

## Vuelta atrás

Documento solo de texto. Se revierte con `git revert` del merge.
