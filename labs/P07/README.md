# P07 — Planificar y supervisar una funcionalidad multiarchivo

Duración docente: 80 minutos. El checkpoint inicial de P07 es 88a8efdd902fcbb65bdce3ec7eebb84cfc082ddf. La rama main contiene ahora la solución P07 y el material inicial P08. Para repetir P07 utiliza el checkpoint inicial indicado. Recupera el checkpoint público indicado por el instructor, conservando el trabajo anterior si lo necesitas. No es necesario aplicar parches. Solo datos sintéticos y una base Oracle propia. No reconstruyas el contenedor, no ejecutes init ni cambies privilegios. No publiques ni reenvíes el puerto del laboratorio.

## Petición de negocio

Implementar PATCH /claims/{id}/status. Un siniestro OPEN puede pasar a IN_REVIEW; uno IN_REVIEW puede pasar a APPROVED o REJECTED. Los estados finales son irreversibles. No se admiten saltos ni transiciones al mismo estado. El motivo es obligatorio y no puede estar vacío o contener solo espacios al rechazar. El cambio y su auditoría Oracle son una sola unidad transaccional: confirmar ambos o revertir ambos.

## Contrato de aceptación

- Cuerpo JSON: status (estado destino) y reason (opcional salvo rechazo); los estados se expresan en mayúsculas. Se permite normalización razonable, pero nunca aceptar valores ajenos al dominio. Motivo máximo 200 caracteres; sin truncamiento silencioso.
- Éxito: HTTP 200 o 204. Entrada inválida: 400. Recurso inexistente o ajeno: 404. Transición prohibida: 409. Identidad ausente, desconocida o múltiple: 401. Fallo inesperado de persistencia: 500 con respuesta pública genérica.
- Mantener la identidad simulada de P06: exactamente una cabecera X-Lab-Identity con CUSTOMER-A o CUSTOMER-B; la póliza propietaria del siniestro debe pertenecer a la identidad. No es autenticación real. No modificar los contratos anteriores.
- La nueva ruta solo se expone en un modo explícito P07Lab, con opt-in P07_LAB_ENABLED=1, escucha exclusivamente loopback 18087 y GET /health que identifica status healthy, database oracle y mode P07Lab. El modo normal no expone PATCH. Conservar P06Lab y sus controles. Nunca reenviar 18087.
- Una transición válida añade exactamente una fila CLAIM_AUDIT con claim_id, old_status, new_status, changed_at y reason cuando se suministre; una transición rechazada no produce escrituras. No registrar secretos ni datos reales. Usar parámetros Oracle y mantener el contrato de autorización durante la escritura.
- Si falla la inserción de auditoría después de actualizar el estado, el estado persistido debe permanecer como antes. No introducir COMMIT intermedio ni auditoría autónoma. Identificar quién controla la transacción.
- El plan debe abordar API, aplicación, repositorio, PL/SQL y pruebas, sin prescribir una lista de archivos. Mantener el comportamiento de P00–P06, incluyendo tests y paquete existente. No rebajar las pruebas para obtener verde.

## Preparación previa al reloj docente

Comprueba que Python dispone de su biblioteca estándar mediante `python3 -c 'import json, http.client, subprocess, pathlib'`. Si falla, usa un intérprete completo ya disponible y consulta al instructor; no reconstruyas ni instales paquetes a ciegas durante la clase.

```bash
bash scripts/sql.sh database/labs/p07/001-audit.sql
dotnet build Insurance.slnx
python3 scripts/validate-p07.py --fixture-only
```

La migración incremental crea CLAIM_AUDIT si no existe; no modifica tablas previas ni carga semillas globales. La prueba de material crea dos pólizas y siete siniestros reservados, verifica la restricción didáctica de auditoría y limpia únicamente esas filas. Ante colisión, se detiene sin borrar datos existentes. La restricción P07_AUDIT_FAULT_CK rechaza toda auditoría del siniestro 970707: fallo real y exclusivo del laboratorio, no una regla de producción. No eliminarla ni deshabilitarla para superar las pruebas. No se requieren triggers.

## Recorrido

1. Ask: explicar una regla existente. Inline Edit: edición localizada que preserve su comportamiento.
2. Agent en Plan: propuesta sin ejecutar código ni editar archivos; revisar alcance, errores, seguridad, atomicidad, pruebas y recuperación antes de aprobar.
3. Agent en Interactive con permisos manuales: implementar por etapas, revisar diferencias y al menos una solicitud de herramienta. No autorizar cambios de secretos, borrados amplios, red externa, commits/push ni acciones fuera del laboratorio. Interrumpir/reorientar si se desvía.
4. Revisar y, si el agente modificó el paquete PL/SQL, instalar su versión revisada mediante scripts/sql.sh. Ejecutar validaciones independientes.

```bash
bash scripts/smoke.sh
node scripts/validate-p06.mjs --expect-fixed
python3 scripts/validate-p07.py --expect-implemented
git diff --check
git status --short
```

No modificar el validador independiente ni su esquema de fallo para acomodar la solución. El validador ejecuta la API localmente, usa conexiones SQL independientes para observar estado y auditoría y retira sus fixtures al finalizar. Si la limpieza falla o se interrumpe el proceso, detente y consulta al instructor antes de repetir. No ejecutes init para recuperar el ejercicio.

El resultado se acepta por comportamiento y evidencia, no por igualdad con una solución de referencia. Registrar plan, permiso concedido, decisión de conservar o deshacer y justificación de aceptación. Si Agent no funciona por cuota o política, seguir la demostración y dejar la ejecución agéntica individual pendiente.
