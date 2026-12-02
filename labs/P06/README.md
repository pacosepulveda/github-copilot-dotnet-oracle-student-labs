# P06 — Desarrollo seguro asistido por Copilot

Duración docente planificada: 60 minutos. Solo Copilot Chat Ask; aplicar manualmente cambios revisados. No usar Agent, Plan ni CLI.

## Preparación previa (fuera de los 60 minutos)

El checkpoint inicial de P06 es 48794921c26b71b74468acb471f6c1f0552d83f7. La rama main contiene ahora la solución P06 y el material inicial P07. Para repetir P06 utiliza el checkpoint inicial indicado. Recupera el checkpoint indicado por el instructor, conservando el trabajo anterior si lo necesitas. No reconstruyas el contenedor ni reinicialices Oracle. Instala el paquete de referencia con `bash scripts/sql.sh database/packages/pkg_claims.sql`. El validador Node.js no requiere Python; se conserva el original Python como alternativa. El modo P06Lab requiere opt-in explícito y escucha únicamente en loopback:18086. No reenviar ni publicar ese puerto, ni utilizar datos reales.

En Codespaces o Dev Container, si Semgrep no está disponible, instalar una vez:

```bash
(
set -euo pipefail
sudo apt-get update
sudo apt-get install -y python3-venv
mkdir -p "$HOME/.local/venvs"
python3 -m venv "$HOME/.local/venvs/semgrep-p06"
"$HOME/.local/venvs/semgrep-p06/bin/python" -m pip install "semgrep==1.187.0"
SEMGREP_SEND_METRICS=off SEMGREP_ENABLE_VERSION_CHECK=0 "$HOME/.local/venvs/semgrep-p06/bin/semgrep" --version
)
```

python3-venv proporciona pip dentro del entorno virtual; no se necesita instalar pip globalmente. Se requiere acceso al repositorio de paquetes del sistema y a PyPI. Si falla, avisar al instructor; no insistir con instalaciones bloqueadas durante la clase. El instructor puede demostrar Semgrep en su entorno preparado, registrando la ejecución individual como pendiente. No sustituir Semgrep por grep.

```bash
dotnet build Insurance.slnx
dotnet test tests/Insurance.Tests --no-build
node scripts/validate-p06.mjs --expect-vulnerable
```

Los fallos de seguridad previstos se reproducen deliberadamente; un PASS de este script significa que el estado vulnerable coincide con el diseño, no que sea seguro.

## Recorrido

1. Leer access-policy.md, revisar endpoint, consulta, configuración y paquete PL/SQL con Copilot Ask; registrar hallazgos, impacto y evidencia.
2. Reproducir los resultados iniciales y capturar el análisis estático.
3. Pedir correcciones agrupadas; revisar diff y aceptar manualmente solo los cambios justificados.
4. Repetir Semgrep y consultar avisos NuGet.
5. Validar estado corregido y regresión; explicar riesgos residuales.

```bash
SEMGREP_SEND_METRICS=off SEMGREP_ENABLE_VERSION_CHECK=0 "$HOME/.local/venvs/semgrep-p06/bin/semgrep" scan --metrics=off --config labs/P06/semgrep/rules.yml src/Insurance.Infrastructure/P06ClaimsQuery.cs
SEMGREP_SEND_METRICS=off SEMGREP_ENABLE_VERSION_CHECK=0 "$HOME/.local/venvs/semgrep-p06/bin/semgrep" scan --metrics=off --config labs/P06/semgrep/rules.yml labs/P06/semgrep/examples/EmptyCatch.cs
dotnet package list --vulnerable --include-transitive
```

Reglas didácticas limitadas: no equivalen a un SAST completo. El ejemplo EmptyCatch debe seguir detectándose; no es parte de la aplicación. La consulta de avisos requiere fuentes accesibles; si falla, auditoría inconclusa.

## Verificación posterior

```bash
dotnet build Insurance.slnx
node scripts/validate-p06.mjs --expect-fixed
bash scripts/smoke.sh
```

El validador inicia su propia API local, suministra una configuración ficticia externa en modo corregido y no realiza escrituras en Oracle. No registra credenciales. El ejemplo versionado debe eliminarse, no sustituirse por otra credencial. No cambiar las pruebas anteriores para ocultar regresiones.
