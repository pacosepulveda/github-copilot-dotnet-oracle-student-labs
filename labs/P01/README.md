# P01 — Completaciones, alternativas y Next Edit Suggestions (45 min)

## Preparación (Codespace existente)
Detén la API de P00 si sigue ejecutándose. Desde main, comprueba `git status --short` y, si está limpio, ejecuta:

```bash
git pull --ff-only origin main
bash scripts/doctor.sh
bash scripts/sql.sh database/validation/p00.sql
dotnet run --project tools/Insurance.DbTool -- init
dotnet build Insurance.slnx
```

El comando init es exclusivamente para la base sintética inicial de P00: vuelve a aplicar los datos semilla y el paquete y crea CLAIMS_SEQ si falta. No ejecutarlo sobre datos modificados o prácticas posteriores. No reconstruyas el Codespace. Si hay cambios locales, consulta al instructor antes de actualizar.

## 1. Completaciones C# (12 min)
Abre `src/Insurance.Application/Models.cs` y localiza CoverageRules. Ejecuta:
```bash
dotnet test tests/Insurance.Tests --filter FullyQualifiedName~ClaimValidationServiceTests
```
Algunas pruebas deben fallar intencionadamente. Abre `src/Insurance.Application/ClaimValidationService.cs`, sustituye el TODO y el retorno provisional por un comentario que describa las reglas: importe estrictamente positivo, póliza activa y fecha del incidente dentro de la cobertura (ambos días inclusive). Evalúa la completación inline, acepta solo lo correcto y compara otra propuesta precisando que se debe reutilizar la regla existente. No uses Chat para forzar sugerencias. Repite el filtro de pruebas: 8/8.

## 2. Next Edit Suggestions (5 min)
Renombra manualmente CanRegister a CanRegisterClaim. En `tests/Insurance.Tests/ClaimValidationServiceTests.cs` cambia una referencia y observa si NES propone la siguiente. Si no aparece, corrige manualmente las referencias. No cambies las aserciones. Repite las pruebas.

## 3. API REST (5 min)
Completa los TODO de `src/Insurance.Api/ClaimRegistrationEndpoint.cs` usando sugerencias inline: entrada inválida 400, póliza inexistente 404, validación mediante el método nuevo, creación 201 con Location y error técnico 500 sin detalles internos. Ejecuta `dotnet test tests/Insurance.Tests`: objetivo 20/20.

## 4. Oracle SQL (5 min)
Consulta `database/schema/001-schema.sql`. Completa la condición provisional de `database/labs/p01/active-policies.sql` para devolver pólizas ACTIVE vigentes en la fecha indicada, con límites inclusivos. Ejecuta:
```bash
bash scripts/sql.sh database/labs/p01/active-policies.sql
```
Resultado esperado: 101, 102, 104.

## 5. Verificación y cierre (13 min)
Sigue la demostración del instructor para validar POST 400/404/400/201, recuperar el siniestro creado con GET y verificarlo en Oracle; usa la póliza 104 y elimina exclusivamente el registro sintético creado. Verifica las fechas de frontera y repite smoke y p00.sql tras la limpieza. Detén la API. Revisa git diff --check y git status --short. Conserva tus cambios según indique el instructor.

Copilot Free: las propuestas pueden variar; si inline o NES no están disponibles, continúa con edición manual guiada. Nunca adjuntes .env, credenciales ni datos de producción. Mantén el puerto 8080 privado.
