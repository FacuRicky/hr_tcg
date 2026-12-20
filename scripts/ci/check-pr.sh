#!/bin/sh
# Controles de alcance de un PR: rutas por agente, borrados y archivos sensibles.
# Reglas: docs/01-pipeline-desarrollo.md, secciones 8 y 11.
#
# Uso: sh scripts/ci/check-pr.sh rutas|borrados|sensibles
#
# Codigos de salida:
#   0  OK
#   1  error: bloquea el merge
#   3  aviso: no bloquea, pero pide revision humana (el workflow lo
#      convierte en una anotacion y termina en verde)
#
# Variables de entorno usadas (las pasa .github/workflows/ci.yml):
#   BRANCH, LABELS (separadas por coma), BASE_SHA, HEAD_SHA
# Para pruebas locales: CHANGES_FILE con la salida de "git diff --name-status -M".
#
# AJUSTAR por proyecto: las rutas de owner(), is_test_file() y allowed()
# deben coincidir con la estructura real (docs/01-pipeline-desarrollo.md, seccion 4).

set -u

DELETE_LABEL="borrado-aprobado"
TAB=$(printf '\t')

mode="${1:-}"
branch="${BRANCH:-}"
labels=",${LABELS:-},"

git config --global --add safe.directory "$(pwd)" 2>/dev/null

# Cambios del PR en formato name-status (estado, ruta, ruta nueva si es renombre).
load_changes() {
  if [ -n "${CHANGES_FILE:-}" ]; then
    cat "$CHANGES_FILE"
    return
  fi
  if [ -z "${BASE_SHA:-}" ]; then
    echo "ERROR: falta BASE_SHA" >&2
    return 1
  fi
  head="${HEAD_SHA:-HEAD}"
  base=$(git merge-base "$BASE_SHA" "$head" 2>/dev/null || echo "$BASE_SHA")
  git diff --name-status -M "$base" "$head"
}

# Agente dueño de la rama, segun su sufijo (seccion 8).
owner() {
  case "$branch" in
    *-backend) echo backend ;;
    *-frontend) echo frontend ;;
    *-tests) echo tests ;;
    *-contrato) echo contrato ;;
    *-negocio) echo negocio ;;
    *) echo "" ;;
  esac
}

is_test_file() {
  case "$1" in
    backend/*_test.* | backend/*.test.* | backend/*.spec.* | backend/*/tests/* | backend/*/testdata/*) return 0 ;;
    # Proyectos de test de C#: backend/Tests/ y backend/<Nombre>.Tests/ (ADR 001).
    # En sh, * tambien acepta "/": backend/*.Tests/* cubre proyectos anidados.
    backend/Tests/* | backend/*.Tests/* | backend/tests/* | backend/testdata/*) return 0 ;;
    frontend/*.test.* | frontend/*.spec.* | frontend/*/tests/* | frontend/*/testdata/*) return 0 ;;
    frontend/tests/* | frontend/testdata/*) return 0 ;;
    e2e/*) return 0 ;;
  esac
  return 1
}

# Rutas que cualquier agente puede tocar: su plan, informes de revision
# y el plan de tareas.
is_common() {
  case "$1" in
    docs/planes/* | docs/reviews/* | docs/03-tareas.md) return 0 ;;
  esac
  return 1
}

# Archivos que gobiernan el proceso. Ningun agente los modifica: solo se cambian
# desde la sesion principal, a pedido del humano, en una rama sin sufijo de agente.
is_governance() {
  case "$1" in
    .github/* | scripts/ci/* | .kiro/* | AGENTS.md) return 0 ;;
  esac
  return 1
}

allowed() {
  who="$1"
  path="$2"
  is_common "$path" && return 0
  case "$who" in
    backend)
      case "$path" in
        backend/*) if is_test_file "$path"; then return 1; fi; return 0 ;;
      esac
      ;;
    frontend)
      case "$path" in
        frontend/*) if is_test_file "$path"; then return 1; fi; return 0 ;;
      esac
      ;;
    tests)
      if is_test_file "$path"; then return 0; fi
      ;;
    contrato)
      case "$path" in
        contract/* | docs/adr/* | docs/02-diseno-solucion.md | README.md) return 0 ;;
      esac
      ;;
    negocio)
      case "$path" in
        docs/negocio/*) return 0 ;;
      esac
      ;;
  esac
  return 1
}

is_sensitive() {
  case "$1" in
    .github/* | scripts/ci/* | .kiro/* | AGENTS.md | .gitattributes | .markdownlint-cli2.jsonc | docs/01-pipeline-desarrollo.md) return 0 ;;
  esac
  return 1
}

check_rutas() {
  who=$(owner)
  echo "Rama: $branch"
  if [ -z "$who" ]; then
    echo "AVISO: la rama no tiene sufijo de agente (-backend, -frontend, -tests, -contrato, -negocio)."
    echo "No se verifica la propiedad de rutas. Revisar a mano los archivos del PR:"
    printf '%s\n' "$CHANGES" | sed 's/^/  /'
    return 3
  fi
  echo "Agente dueno: $who"
  bad=0
  while IFS="$TAB" read -r status path newpath; do
    [ -z "$status" ] && continue
    for p in "$path" ${newpath:+"$newpath"}; do
      if is_governance "$p"; then
        echo "ERROR: $p es un archivo de gobierno. Solo se modifica desde la sesion principal, en una rama sin sufijo de agente."
        bad=$((bad + 1))
      elif ! allowed "$who" "$p"; then
        echo "ERROR: el agente '$who' no puede modificar $p"
        bad=$((bad + 1))
      fi
    done
  done <<EOF
$CHANGES
EOF
  if [ "$bad" -gt 0 ]; then
    echo "Rutas: $bad archivo(s) fuera de las rutas del agente. Ver seccion 3 del documento de pipeline."
    return 1
  fi
  echo "Rutas: OK"
  return 0
}

check_borrados() {
  deleted=$(printf '%s\n' "$CHANGES" | awk -F "$TAB" '$1 == "D" { print $2 }')
  if [ -z "$deleted" ]; then
    echo "Borrados: ninguno"
    return 0
  fi
  echo "Archivos borrados en este PR:"
  printf '%s\n' "$deleted" | sed 's/^/  /'
  case "$labels" in
    *",$DELETE_LABEL,"*)
      echo "AVISO: el PR tiene la etiqueta '$DELETE_LABEL'. Confirma que cada borrado es intencional."
      return 3
      ;;
  esac
  echo "ERROR: el PR borra archivos sin la etiqueta '$DELETE_LABEL'."
  echo "Si los borrados son intencionales, agrega la etiqueta al PR: el check se vuelve a ejecutar solo."
  return 1
}

check_sensibles() {
  found=""
  while IFS="$TAB" read -r status path newpath; do
    [ -z "$status" ] && continue
    for p in "$path" ${newpath:+"$newpath"}; do
      if is_sensitive "$p"; then
        found="${found}  ${status} ${p}
"
      fi
    done
  done <<EOF
$CHANGES
EOF
  if [ -z "$found" ]; then
    echo "Archivos sensibles: sin cambios"
    return 0
  fi
  echo "AVISO: este PR modifica archivos sensibles. Revisalos linea por linea antes de mergear:"
  printf '%s' "$found"
  echo "Si cambia .github/ o scripts/ci/: confirma que no se quitaron ni debilitaron"
  echo "los jobs pr-convenciones, pr-rutas, pr-borrados, pr-archivos-sensibles y security-secretos."
  return 3
}

CHANGES=$(load_changes) || exit 1

case "$mode" in
  rutas) check_rutas ;;
  borrados) check_borrados ;;
  sensibles) check_sensibles ;;
  *)
    echo "Uso: $0 rutas|borrados|sensibles" >&2
    exit 1
    ;;
esac
exit $?
