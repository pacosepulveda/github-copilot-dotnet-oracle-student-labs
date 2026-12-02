# P04 — Refactorización y modernización sin regresiones

Duración: 55 minutos. El checkpoint de entrada P04 es el commit 4fa97430362b561f506a623abfda2b69a94d413f. La rama main contiene ahora la solución P04 y el material inicial P05. Usa el checkpoint indicado por el instructor si necesitas repetir P04. Sigue las instrucciones del instructor para crear una rama local desde el checkpoint público, guardando antes tus commits y cambios. No necesitas aplicar parches ni utilizar Python.

Detén solo tu API manual si está activa. Desde el Dev Container existente, instala el paquete Oracle actualizado y ejecuta la línea base:

```bash
bash scripts/sql.sh database/packages/pkg_claims.sql &&
bash scripts/sql.sh database/validation/p04-characterization.sql &&
dotnet test tests/Insurance.Tests
```

Se esperan PASS en Oracle, 2 siniestros y 1500 para la póliza 101 en el intervalo del fixture, y 44 pruebas correctas sin fallos ni omitidas en la referencia. Si tus datos han cambiado, avisa al instructor; no reinicialices Oracle para borrar datos.

## Objetivo del ejercicio

Con Copilot Chat en Ask, analiza y refactoriza el validador legacy y el procedimiento Oracle sin alterar reglas, firmas, fechas, tratamiento de NULL ni resultados. Moderniza el fragmento separado de controlador sin añadir rutas o dependencias. Conserva intactas las pruebas. Sigue las instrucciones del instructor.

## Verificación

Tras la refactorización, repite el fixture de Oracle (después de instalar el paquete modificado) y las pruebas de caracterización. Tras modernizar, ejecuta `bash scripts/smoke.sh`. Inspecciona `git diff` y confirma que no cambiaste las pruebas ni funcionalidades ajenas. No necesitas actualizar .NET, NuGet o la base de datos.
