# P03 — Comprender, implementar y documentar una API y PL/SQL (60 min)

## Punto de partida

Para realizar P03 desde cero, usa el checkpoint P02 indicado por el instructor. La rama `main` incluye ahora la solución de referencia P03 y el material inicial P04. Sigue las instrucciones del instructor para actualizar el entorno. Detén la API anterior con Ctrl+C. Conserva tu trabajo si lo necesitas en una rama o stash antes de recuperar el checkpoint. No borres volúmenes Oracle ni reconstruyas el contenedor para actualizar el código.

Comprueba `git status --short`, la rama y el remoto. Una vez en el checkpoint, ejecuta:

```bash
bash scripts/doctor.sh
bash scripts/sql.sh database/validation/p00.sql
bash scripts/smoke.sh
```

En el checkpoint de entrada P03 (P02 resuelta) se esperan 30 pruebas correctas y Smoke PASS. Si el entorno es recién creado y Oracle no se ha inicializado, consulta al instructor antes de ejecutar `dotnet run --project tools/Insurance.DbTool -- init`. No lo uses como reset general de datos.

## Escenario y contrato

Implementar `GET /policies/{id}/claims/summary` en la aplicación existente. Es una operación de solo lectura. Devuelve `policyId` (long), `claimCount` (int), `totalAmount` (decimal, número JSON) y `byStatus` (objeto con recuento por estado presente). Una póliza existente sin siniestros devuelve 200 con ceros y objeto vacío; una inexistente devuelve 404 sin cuerpo. Las pólizas suspendidas también se pueden consultar.

| Póliza | HTTP | Recuento | Total | Estados |
|---|---:|---:|---:|---|
| 101 | 200 | 2 | 1500 | OPEN:1, IN_REVIEW:1 |
| 102 | 200 | 1 | 250 | APPROVED:1 |
| 103 | 200 | 0 | 0 | vacío |
| 104 | 200 | 0 | 0 | vacío |
| 99999 | 404 | — | — | sin cuerpo |

## Actividades

1. **Exploración asistida.** En Copilot Chat, modo Ask, analiza el flujo de GET /claims con filtros. Adjunta Program.cs, ClaimListEndpoint.cs, Models.cs, OracleClaimsRepository.cs y database/packages/pkg_claims.sql. Contrasta métodos, dependencias y comportamiento de la función PL/SQL con el código real.
2. **Generación.** Solicita los cambios acotados del modelo, contrato del repositorio, implementación Oracle, endpoint y registro de ruta. Agrega en Oracle con SQL parametrizado, distingue póliza inexistente de vacía, usa decimal y conserva los endpoints existentes. Adapta los dobles de prueba afectados. Genera pruebas unitarias de 200 con datos, 200 sin siniestros y 404.
3. **Documentación.** Genera comentarios XML, documentación fiel a la función PL/SQL y ejemplos HTTP en el README. No inventes autenticación, monedas, efectos laterales o llamadas inexistentes.
4. **Datos sintéticos y validación.** Genera una consulta CTE aislada, de solo lectura, con cantidades fraccionarias y varios siniestros por estado; no alteres el seed. Genera un script HTTP con aserciones para los cinco casos del contrato. Revisa y ejecuta ambos; contrasta resultados contra una consulta SQL independiente. La consulta del fixture debe empezar directamente por WITH y no incluir punto y coma final ni /.
5. **Verificación.** Comprueba HTTP y OpenAPI en una API local (puerto privado 8080), ejecuta smoke, revisa el diff y conserva el trabajo local. Un mensaje de Copilot no sustituye la evidencia de ejecución.

Usa Ask, no Agent ni Plan. Sigue los prompts del instructor. Apply in Editor es opcional: copia únicamente los fragmentos necesarios o utiliza Insert at Cursor si corresponde. No aceptes cambios fuera del alcance, no añadas paquetes ni cambies el esquema o los datos del curso. No compartas secretos. Se evalúa el comportamiento, no la igualdad textual del código generado.

## Validación de la referencia publicada

Con la API local en ejecución y los datos semilla originales: `node scripts/validate-p03.mjs` (cinco casos). El script `scripts/validate-p03.py` es una alternativa si Python funciona. El fixture `bash scripts/sql.sh database/validation/p03-synthetic.sql` es de solo lectura y no requiere Python.
