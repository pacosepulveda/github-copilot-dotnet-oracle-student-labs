#!/usr/bin/env bash
set -euo pipefail

readonly SCRIPT_DIR="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
readonly REPO_ROOT="$(cd -- "$SCRIPT_DIR/.." && pwd)"

if (($# > 1)); then
    printf 'Error: se admite como máximo el argumento --fail-demo.\n' >&2
    exit 2
fi

sql_file="database/validation/p04-characterization.sql"
if (($# == 1)); then
    if [[ "$1" != "--fail-demo" ]]; then
        printf 'Error: argumento no reconocido: %s\n' "$1" >&2
        exit 2
    fi
    sql_file="database/validation/p08-intentionally-missing.sql"
fi

cd -- "$REPO_ROOT"

printf '[1/4] Compilando la solución...\n'
dotnet build Insurance.slnx

printf '[2/4] Ejecutando las pruebas...\n'
dotnet test tests/Insurance.Tests --no-build

printf '[3/4] Comprobando la base de datos mediante Insurance.DbTool...\n'
dotnet run --project tools/Insurance.DbTool --no-build -- check

printf '[4/4] Ejecutando la validación SQL: %s\n' "$sql_file"
bash scripts/sql.sh "$sql_file"

printf 'Todas las comprobaciones terminaron correctamente.\n'
