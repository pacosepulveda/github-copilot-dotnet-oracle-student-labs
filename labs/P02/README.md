# P02 — Chat, ingeniería de prompts y gestión del contexto (55 min)

## Punto de partida
La rama main contiene la solución común de P01. No contiene la implementación de filtros de P02.

En el Codespace existente, detén la API con Ctrl+C. El instructor ha decidido que no se conservarán las modificaciones locales de P01. Los siguientes comandos descartan cambios locales en archivos versionados y commits locales de main. Comprueba primero que origin corresponde a este repositorio público y que estás en main.

```bash
git remote -v
git branch --show-current
git fetch origin
git reset --hard origin/main
git status --short
```

No reconstruyas el contenedor. No ejecutes git clean -fdx ni borres .devcontainer/.env. Los archivos temporales ignorados de .local no se necesitan para el ejercicio. El reset de Git no modifica Oracle.

```bash
bash scripts/sql.sh database/validation/p00.sql
bash scripts/smoke.sh
```

Esperado: cuatro pólizas, tres siniestros, total póliza 101 = 1500, total global = 1750, 20 pruebas correctas y Smoke PASS. Si quedan siniestros de prueba, identifícalos y consulta al instructor para limpiar solo esos registros; no reinicialices Oracle indiscriminadamente.

## Escenario y contrato
Ampliar GET /claims sin crear rutas nuevas. Los filtros status y policyId son opcionales, combinables mediante AND. Normalizar status con Trim y ToUpperInvariant. Admitir OPEN, IN_REVIEW, APPROVED, REJECTED. Estado inválido o policyId <= 0: HTTP 400. Mantener el orden por id y POST /claims. Sin coincidencias: HTTP 200 con [].

| Petición | Resultado esperado |
|---|---|
| GET /claims | 200: 1001, 1002, 1003 |
| GET /claims?status=OPEN | 200: 1001 |
| GET /claims?policyId=101 | 200: 1001, 1002 |
| GET /claims?status=OPEN&policyId=101 | 200: 1001 |
| GET /claims?status=APPROVED&policyId=101 | 200: [] |
| GET /claims?status=INVALID | 400 |
| GET /claims?policyId=0 | 400 |

## Actividades
1. Contexto implícito y selección: abrir src/Insurance.Api/Program.cs. En Ask preguntar qué filtros admite GET /claims y cómo llegan los datos desde Oracle, sin editar ni ejecutar comandos. Repetir con la línea MapGet seleccionada en una conversación nueva, siguiendo la demostración del instructor.
2. Referencias explícitas: adjuntar Program.cs, src/Insurance.Application/Models.cs, src/Insurance.Infrastructure/OracleClaimsRepository.cs y database/schema/001-schema.sql. Solicitar análisis de impacto, columnas, estados y prevención de SQL injection. Contrastar las referencias y localizar los dobles de prueba.
3. Zero-shot y few-shot: comparar una petición de diseño sin ejemplos con otra que incluya los dos ejemplos HTTP indicados por el instructor. Evaluar requisitos, supuestos, seguridad y dependencias; Auto puede seleccionar modelos distintos.
4. Historial: solicitar recuperar los ejemplos en la conversación original y en una nueva. No confundir historial con contexto automático o documentación versionada.
5. Implementación: pedir primero un plan acotado y luego cambios incrementales. Mantener la arquitectura y las 20 pruebas existentes. Actualizar contrato del repositorio, implementación Oracle, dobles de prueba, endpoint y registro de ruta. Usar BindByName y parámetros ODP.NET; no concatenar valores del usuario. No añadir dependencias, índices ni cambios de esquema. Crear pruebas de filtros válidos, inválidos, combinados y vacíos.
6. Verificación: ejecutar dotnet test tests/Insurance.Tests, probar el contrato HTTP, ejecutar bash scripts/smoke.sh y revisar git diff --check.
7. Cierre: redactar tres prompts reutilizables (análisis .NET, Oracle, revisión de seguridad). Registrar diferencias observadas y consumo si la interfaz lo muestra.

Copilot Free: utilizar Ask y Auto, no repetir peticiones para forzar respuestas. Si se agota la cuota, seguir la demostración y los bloques de referencia del instructor. No enviar secretos ni datos reales. Mantener el puerto 8080 privado.
