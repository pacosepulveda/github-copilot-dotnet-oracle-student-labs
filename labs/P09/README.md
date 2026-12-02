# P09 — Personalización y extensibilidad (20 minutos)

La entrada común contiene la solución de P08 y el material inicial de P09. P08 no es un prerrequisito funcional de este ejercicio; se puede utilizar la aplicación de referencia. Recupera el checkpoint público indicado por el instructor, conservando el trabajo anterior si lo necesitas. No es necesario aplicar parches. No modificar código .NET, SQL ni datos. Usar chats nuevos y revisar cualquier permiso solicitado. Material preparado por el instructor: las plantillas .txt no son personalizaciones activas. No activar todo antes de la línea base.

Preparación fuera del reloj: desde raíz, `npm ci --prefix labs/P09/mcp --ignore-scripts --no-audit --no-fund`. No ejecutar como root. No iniciar el servidor a mano. Revisar server.mjs y claim-schema.json. Si falla instalación o política, seguir demo instructor, sin forzar.

## 1. Instrucciones
Copilot harness, chat nuevo, Ask. Antes de activar archivos:
> Revisa src/Insurance.Api/ClaimRegistrationEndpoint.cs. Resume los hallazgos y recomendaciones con evidencia del código. No modifiques archivos.

Guardar respuesta. Revisar las dos plantillas, después desde raíz:
```bash
mkdir -p .github/instructions
cp -n labs/P09/templates/copilot-instructions.md.txt .github/copilot-instructions.md
cp -n labs/P09/templates/oracle.instructions.md.txt .github/instructions/oracle.instructions.md
```
Si destino ya existe, no sobrescribir: revisar y coordinar con instructor. Nueva sesión Copilot/Ask, mismo modelo si posible; repetir exactamente la petición. Comparar formato y criterios. Abrir o adjuntar database/packages/pkg_claims.sql y pedir revisión breve sin cambios; buscar referencia a instrucciones por ruta, reglas de NULL/fechas/transacciones. No asumir que una respuesta correcta demuestra carga: consultar referencias o personalizaciones/log si disponible. No exigir que antes sea peor.

## 2. Prompt file
```bash
mkdir -p .github/prompts
cp -n labs/P09/templates/review-endpoint.prompt.md.txt .github/prompts/review-endpoint.prompt.md
```
Mostrar archivo. Seleccionar Local harness en chat nuevo, invocar el comando reconocido /review-endpoint (seleccionarlo de la lista) con src/Insurance.Api/ClaimRegistrationEndpoint.cs y después con src/Insurance.Api/ClaimStatusEndpoint.cs, preferiblemente en sesión nueva. Adjuntar explícitamente cada archivo mediante Add Context: escribir su ruta en el prompt no equivale a adjuntarlo. Revisar dos salidas: contrato, documentación y seguridad. Si Local no existe o está bloqueado, registrar Lab 10.2 no verificado; una Skill no acredita reutilización del prompt file.

## 3. Skill
```bash
mkdir -p .github/skills/oracle-review
cp -n labs/P09/templates/SKILL.md.txt .github/skills/oracle-review/SKILL.md
```
Copilot harness, chat nuevo, Agent supervisado. Adjuntar database/packages/pkg_claims.sql. Mostrar descubrimiento y pedir usar oracle-review para revisar database/packages/pkg_claims.sql sin editar ni ejecutar SQL. Seleccionar /oracle-review si disponible. Comprobar evidencia de carga y resultado. Si Free/política bloquea, demo instructor y estado individual pendiente.

## 4. MCP
```bash
cp -n labs/P09/templates/mcp.json.txt .mcp.json
```
No sobrescribir configuración existente. Revisar comando y herramienta permitida. Copilot harness, chat nuevo, Agent con aprobación manual. En Chat: comprobar p09-claims con /mcp list o en Open Customizations > MCP Servers; confiar/iniciar solo el servidor revisado. Pedir:
> Invoca la herramienta MCP describe_claim_schema de p09-claims para describir las columnas y restricciones del esquema ficticio. No leas el JSON directamente, no consultes Oracle ni modifiques archivos. Indica fuente y límites de la información.

Revisar permiso concreto y llamada real en actividad del agente. No aceptar una respuesta inventada o lectura directa del JSON como evidencia MCP. El servidor solo devuelve un snapshot sintético; no es el esquema Oracle real. Si no arranca, comprobar salida de MCP y ruta de Node, no instalar otras herramientas en clase. Detener servidor al terminar si la interfaz lo permite.

## 5. Debrief
Instrucciones = reglas persistentes; prompt = tarea reutilizable invocada en Local; skill = procedimiento reutilizable del agente; MCP = capacidad de herramienta. Registrar comparación antes/después, dos usos reales del prompt, evidencia de skill y llamada MCP. No exigir igualdad textual. Anotar bloqueos sin declarar competencias no observadas. No ejecutar regresión .NET/Oracle en clase: no se cambió la aplicación.

Documentación: https://code.visualstudio.com/docs/agent-customization/prompt-files ; https://code.visualstudio.com/docs/agent-customization/agent-skills ; https://code.visualstudio.com/docs/agents/reference/mcp-configuration .
