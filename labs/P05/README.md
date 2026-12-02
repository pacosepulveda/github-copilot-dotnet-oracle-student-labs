# P05 — Testing, casos límite y diagnóstico con Copilot

65 minutos. Trabajar en Copilot Chat / Ask, con revisión humana. No usar Agent,
Plan ni CLI. Mantener las pruebas anteriores. No modificar la base de datos
para ocultar un fallo ni cambiar las expectativas para obtener un resultado verde.

## Escenario

Una solicitud de registro de siniestro legítima durante el último día de
vigencia puede ser rechazada. Investigar con pruebas y evidencias.

## Material inicial

- tests/Insurance.Tests/P05RegistrationTests.cs: prueba inicial deliberadamente débil.
- tests/Insurance.Tests/Fixtures/P05FakeClaimsRepository.cs: doble sin Oracle.
- fixtures/incomplete-test-proposal.md: respaldo para la crítica de una propuesta.
- fixtures/ora-00904.sql y ora-00904.log: incidente SQL aislado.
- database/validation/p05-integration.sql: ejecución real de PKG_CLAIMS.
- scripts/validate-p05.mjs: comprobación independiente HTTP/Oracle (puerto local 18085).
- scripts/reset-p05.sh: limpieza únicamente por marcador sintético exacto.

## Preparación del checkpoint común

El checkpoint inicial de P05 es 7c2e76d941fc7bc7a10fd4e08a217f0b18a54de4. La rama main contiene ahora la solución P05 y el material inicial P06. Para repetir P05 utiliza el checkpoint inicial indicado.
Guarda el trabajo anterior si lo necesitas y recupera el checkpoint indicado
por el instructor. No apliques parches ni reconstruyas el contenedor.

Instala el paquete Oracle de referencia (no modifica tablas ni datos):

```bash
bash scripts/sql.sh database/packages/pkg_claims.sql
dotnet build Insurance.slnx
dotnet test tests/Insurance.Tests --no-build
node scripts/validate-p05.mjs --expect-bug
bash scripts/sql.sh database/validation/p05-integration.sql
```

La referencia inicial tiene 45 pruebas correctas y el HTTP 400 intencionado.
El script Python original se conserva como alternativa si Python funciona.
La única nueva dependencia prevista es coverlet.collector para cobertura.

## Recorrido

1. Guardar la primera propuesta de Copilot; revisar y fortalecer sus aserciones.
2. Generar pruebas aisladas usando el fake; distinguirlas de una integración.
3. Reproducir el defecto con una prueba roja; contrastar código y SQL, corregir
   mínimamente con Copilot y repetir la misma prueba.
4. Diagnosticar y corregir la consulta aislada de ORA-00904.

El instructor indicará cuándo ejecutar las comprobaciones. No se requiere
reconstruir el contenedor, cambiar el esquema ni ejecutar DbTool init.

## Verificación (tras corregir)

Desde la raíz, con la API manual detenida si ocupa el puerto 8080:

```bash
bash scripts/smoke.sh
node scripts/validate-p05.mjs --expect-fixed
bash scripts/sql.sh database/validation/p05-integration.sql
```

El smoke incluye compilación y todas las pruebas. La comprobación HTTP usa
su propio proceso local y limpia solo el registro de esa ejecución. Si una
interrupción impide la limpieza, conservar el marcador mostrado y usar
`bash scripts/reset-p05.sh <marcador exacto>` en el entorno propio.
No limpiar otros registros ni reinicializar Oracle. La recuperación de
código se realiza en una copia/rama separada, conservando el trabajo previo.

La cobertura de líneas y ramas se demuestra en la exposición M06 con
`dotnet test tests/Insurance.Tests --collect:"XPlat Code Coverage"`.
