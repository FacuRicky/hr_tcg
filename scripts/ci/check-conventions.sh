#!/bin/sh
# Verifica las convenciones de un PR: nombre de rama, titulo y commits.
# Reglas: docs/01-pipeline-desarrollo.md, seccion 8.
#
# Variables de entorno usadas (las pasa .github/workflows/ci.yml):
#   BRANCH, PR_TITLE, BASE_SHA, HEAD_SHA

set -u

TYPES='feat|fix|docs|test|chore|refactor|ci|build|perf'
SUBJECT_RE="^(${TYPES})(\([a-z0-9-]+\))?!?: [^ ].*$"
BRANCH_RE="^(${TYPES})/T-[0-9]{3}-[a-z0-9-]+$"
MAX_SUBJECT=72

errors=0

fail() {
  echo "ERROR: $1"
  errors=$((errors + 1))
}

# Devuelve 0 si el texto tiene caracteres fuera de ASCII imprimible
# (por ejemplo n con tilde o vocales con tilde).
has_non_ascii() {
  printf '%s\n' "$1" | LC_ALL=C grep -q '[^[:print:][:space:]]'
}

git config --global --add safe.directory "$(pwd)" 2>/dev/null

# 1. Rama
branch="${BRANCH:-}"
echo "Rama: $branch"
if ! printf '%s\n' "$branch" | grep -Eq "$BRANCH_RE"; then
  fail "la rama '$branch' no sigue el formato <tipo>/T-NNN-resumen (minusculas, numeros y guiones)"
fi

# 2. Titulo del PR (se ignora el prefijo Draft:)
title="${PR_TITLE:-}"
title="${title#Draft: }"
echo "Titulo: $title"
if ! printf '%s\n' "$title" | grep -Eq "$SUBJECT_RE"; then
  fail "el titulo del PR no sigue Conventional Commits: $title"
fi
if has_non_ascii "$title"; then
  fail "el titulo del PR tiene caracteres no ASCII"
fi

# 3. Commits del PR (sin merges), desde el ancestro comun con la base.
head="${HEAD_SHA:-HEAD}"
if [ -z "${BASE_SHA:-}" ]; then
  fail "no se encontro BASE_SHA"
else
  base=$(git merge-base "$BASE_SHA" "$head" 2>/dev/null || echo "$BASE_SHA")
  count=0
  for sha in $(git rev-list --no-merges "${base}..${head}"); do
    count=$((count + 1))
    short=$(git rev-parse --short "$sha")
    subject=$(git log -1 --format=%s "$sha")
    message=$(git log -1 --format=%B "$sha")
    echo "Commit $short: $subject"
    if ! printf '%s\n' "$subject" | grep -Eq "$SUBJECT_RE"; then
      fail "commit $short: el asunto no sigue Conventional Commits"
    fi
    if [ "${#subject}" -gt "$MAX_SUBJECT" ]; then
      fail "commit $short: el asunto supera $MAX_SUBJECT caracteres"
    fi
    if has_non_ascii "$message"; then
      fail "commit $short: el mensaje tiene caracteres no ASCII"
    fi
  done
  if [ "$count" -eq 0 ]; then
    fail "no se encontraron commits entre ${base} y ${head}"
  fi
fi

if [ "$errors" -gt 0 ]; then
  echo "Convenciones: $errors error(es). Ver docs/01-pipeline-desarrollo.md, seccion 8."
  exit 1
fi
echo "Convenciones: OK"
