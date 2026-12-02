# P08 — Copilot CLI y automatización reproducible

Duración: 55 minutos. El checkpoint inicial de P08 es 0f71718111a83b2278db270bd5722d90c22af194. La rama main contiene ahora la solución P08 y el material inicial P09. Para repetir P08 utiliza el checkpoint inicial indicado. Recupera el checkpoint público indicado por el instructor, conservando el trabajo anterior si lo necesitas. No es necesario aplicar parches. Usar Copilot CLI en modo Interactive con Manual Approval; comprobar cuenta y directorio. No usar permisos globales, MCP ni agentes personalizados. No leer ni mostrar .env, tokens, credenciales o archivos de configuración personales. No instalar paquetes, modificar C#/PL/SQL, reinicializar Oracle, hacer commit/push mediante el agente ni insertar datos generados.

## Preparación previa

Desde el Dev Container existente, antes de usar el CLI:

```bash
bash scripts/sql.sh database/labs/p07/001-audit.sql &&
bash scripts/sql.sh database/packages/pkg_claims.sql &&
dotnet build Insurance.slnx &&
bash scripts/preflight-p08.sh
```

La tabla de auditoría debe existir antes de instalar el paquete de referencia P07. No ejecutar init ni reconstruir el contenedor. Si falta Copilot CLI, consultar al instructor antes de instalar; `bash scripts/install-cli.sh` utiliza npm y necesita acceso a red. Verificar identidad y permisos por separado. El preflight exige que los dos entregables de P08 aún no existan.

## CORE

1. Pedir al CLI que explique un comando compuesto antes de autorizarlo. Describir una operación destructiva hipotética sin ejecutarla. Registrar decisiones de autorización o rechazo.
2. Generar scripts/validate-project.sh mediante el CLI. Revisar rutas, argumentos, permisos, set -euo pipefail y propagación de fallos. El script debe ejecutarse desde una ruta documentada, localizar la raíz del proyecto y verificar build, tests y Oracle con:
   - dotnet build Insurance.slnx
   - dotnet test tests/Insurance.Tests --no-build
   - dotnet run --project tools/Insurance.DbTool --no-build -- check
   - bash scripts/sql.sh database/validation/p04-characterization.sql
   Debe terminar con código 0 solo cuando todas las comprobaciones pasan. Para comprobar un fallo real y seguro, admitir exclusivamente el argumento opcional --fail-demo que sustituye la última ruta SQL por database/validation/p08-intentionally-missing.sql (archivo que debe permanecer ausente). No cambiar ni desactivar tests ni escribir en Oracle. No aceptar rutas arbitrarias. Rechazar otros argumentos. Revisar y corregir si la evidencia lo requiere; no ocultar el error ni imprimir éxito tras fallar.
3. Generar data/examples/claims-demo.json con un array de exactamente tres objetos. Campos: id, policyId, incidentDate, reportedAt, amount, status, description. IDs reservados 980801, 980802 y 980803, una vez cada uno. Pólizas activas 101, 102 o 104; fechas ISO YYYY-MM-DD dentro de la cobertura del incidente (2026, póliza 102 hasta 30/06), comunicación no anterior al incidente. Importe numérico positivo de hasta dos decimales; estados OPEN, IN_REVIEW, APPROVED, REJECTED. Descripción ficticia no vacía, máximo 200 caracteres; sin PII ni secretos. No insertar en Oracle.
4. Repetir la validación normal, revisar diff y registrar al menos dos decisiones de permiso.

## Comprobaciones independientes

Antes de comenzar: bash scripts/preflight-p08.sh

Tras generar y revisar el script: bash -n scripts/validate-project.sh; comprobar modo ejecutable, ejecutar desde Bash en la raíz y observar el código de salida inmediatamente. Ejecutar --fail-demo y comprobar código distinto de cero, luego repetir la ejecución normal. No crear el archivo SQL intencionadamente ausente.

Validar los datos: node scripts/validate-p08-json.mjs

El validador comprueba estructura y reglas sintéticas; la ausencia de PII y secretos requiere además revisión humana. No editar el validador para aprobar resultados incorrectos. Un resultado verde no certifica seguridad ni calidad global. Guardar únicamente los artefactos revisados. Si la licencia, cuota o política bloquea el CLI, informar al instructor; una demostración no equivale a ejecución individual.
