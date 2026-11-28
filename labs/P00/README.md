# P00 — Incorporación al equipo (35 minutos)

**Estado:** entorno técnico validado desde una creación limpia de Codespaces. **Resultado:** demostrar que funcionan la API, Oracle y Copilot, y que puedes comprobar críticamente lo que responde el asistente. Este ejercicio cubre los Labs 1.1, 1.2 y 1.3 del temario.

## Escenario

Te incorporas al proyecto ficticio **Insurance Claims Platform**. El equipo te entrega un repositorio ASP.NET Core con lógica Oracle PL/SQL. Antes de modificar código, debes revisar el entorno y las afirmaciones de GitHub Copilot.

**No necesitas instalar VS Code, .NET ni Oracle en tu ordenador si utilizas Codespaces.** Consulta la [guía de preparación del entorno](../../docs/setup-guide.md) para Codespaces o VS Code con Dev Containers. Nunca incluyas contraseñas reales, tokens ni código no autorizado en tus prompts.

## 1. Autenticación y modalidades (5 min)

1. Sigue el itinerario de la [guía de preparación](../../docs/setup-guide.md) que te indique el instructor. En Codespaces selecciona la rama de inicio y la máquina de 4 núcleos, 16 GB de RAM y 32 GB de disco. Espera a que finalice el bootstrap.
2. Comprueba que VS Code está vinculado a tu identidad de GitHub y que Copilot Chat puede responder. Identifica dónde están las completaciones inline y las funciones de edición/agente disponibles para tu cuenta. Si una función está deshabilitada por políticas de tu organización, anótalo en lugar de intentar saltarte la restricción.
3. No copies ni compartas mensajes de error que contengan credenciales. No abras ni adjuntes `.devcontainer/.env` ni la salida de `env` o `printenv` a Copilot. Ocultar un archivo en el editor o excluirlo de Git no restringe por sí solo el acceso del agente.

## 2. Verificación de API y Oracle (15 min)

Ejecuta en una terminal, uno tras otro:

```bash
bash scripts/doctor.sh
bash scripts/smoke.sh
bash scripts/sql.sh database/validation/p00.sql
```

**Resultado esperado en el entorno inicial validado:** SDK .NET 10, Oracle disponible, paquete y cuerpo `PKG_CLAIMS` válidos, cuatro pólizas sintéticas (101–104) y total de la póliza 101 igual a **1500**. El segundo script debe terminar con `Smoke PASS`. El tercero debe mostrar también tres siniestros y la suma global 1750, sin error ORA. El smoke utiliza el puerto interno 18080 y lo libera al finalizar; el puerto de trabajo sigue siendo 8080.

Después inicia la API:

```bash
dotnet run --project src/Insurance.Api
```

Desde otra terminal comprueba:

```bash
curl -s http://localhost:8080/claims/1001
```

Confirma `policyId` 101 y `amount` 500. Detén la API con Ctrl+C cuando finalices. Mantén el puerto 8080 **privado** y no publiques Oracle.

## 3. Copilot y verificación humana (9 min)

1. Abre `src/Insurance.Api/Program.cs` y `database/packages/pkg_claims.sql`. En Chat pregunta: «Explica qué devuelve el endpoint de siniestros y cómo calcula Oracle el total de la póliza 101; indica archivos y qué no puedes confirmar». Contrasta su respuesta con archivos y consulta realmente ejecutada.
2. Aunque Copilot no cometa errores, evalúa la **afirmación deliberadamente falsa**: «El total de la póliza 101 es 1750 porque el paquete suma todos los siniestros». Explica cómo refutarla con SQL y con el predicado `policy_id`.
3. Busca en la interfaz el selector de modelo y el panel de consumo/uso de Copilot (si tu plan/política los ofrece). Explica qué opción elegirías para una pregunta simple y por qué no siempre es necesario elegir el modelo más costoso.
4. Clasifica la siguiente información según la posibilidad de introducirla en un prompt: (a) código ficticio de este laboratorio, (b) contraseña real, (c) fragmento confidencial de producción no autorizado. Indica cuál sí puede utilizarse.

## 4. Evidencia y debrief (6 min)

Comparte con el instructor **solo**: resultado del smoke; importe Oracle esperado y evidencia; una afirmación IA contrastada; estado de acceso a modelo/consumo; y una precaución de privacidad o propiedad intelectual. Distingue completación, Chat, edición acotada y agente; explica cuál usarías para una tarea de un solo método.

### Criterio de éxito
- API, .NET y Oracle validados con pruebas reproducibles, o incidencia documentada sin secretos.
- Respuesta de Copilot contrastada con código o consulta.
- Disponibilidad de modelo/consumo/políticas identificada, sin asumir permisos.
- Información sensible o no autorizada excluida de prompts.

El resultado no depende de que Copilot produzca un texto idéntico para todos. Si el acceso a Copilot o a Oracle falla, indica qué comprobación queda pendiente: una explicación teórica no sustituye la evidencia ejecutable.
