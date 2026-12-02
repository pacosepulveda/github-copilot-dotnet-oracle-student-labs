# GitHub Copilot — .NET, APIs y Oracle PL/SQL (laboratorios del alumno)

Insurance Claims Platform, escenario ficticio para formación. Entorno inicial P00 validado en GitHub Codespaces.

## Soluciones y material adicional

- **[Soluciones paso a paso P00–P09](solutions/README.md)**: prompts completos, comandos, checkpoints públicos, código de referencia y comprobaciones para repetir las prácticas de forma autónoma.
- **[Guía de Agent Skills en GitHub Copilot](docs/copilot-agent-skills.md)**: descubrimiento, estructura, recursos, seguridad y diferencias con instrucciones, prompts, agentes y MCP.
- **[P10 — Crear, usar y verificar una Agent Skill](labs/P10/README.md)**: laboratorio adicional con datos sintéticos y validación determinista en Node.js; [solución paso a paso](labs/P10/SOLUTION.md).

Para repetir prácticas anteriores, conserva tu trabajo y consulta los checkpoints de las soluciones. Actualizar a `main` no recupera los estados iniciales históricos ni restaura los datos de Oracle.

## Empieza aquí: elige tu entorno

**[Guía completa de preparación del entorno (P00)](docs/setup-guide.md)**. Lee los requisitos iniciales y sigue solo uno de estos cuatro itinerarios:

| Modalidad | Instalación en tu equipo | Pasos |
|---|---|---|
| Codespaces en navegador (recomendada) | Ninguna | [A1 y A2](docs/setup-guide.md#a1-crear-el-entorno) |
| Codespaces en VS Code de escritorio | VS Code + extensión GitHub Codespaces | [A3](docs/setup-guide.md#a3-codespaces-desde-vs-code-de-escritorio) |
| VS Code con Docker local (Linux o Windows/WSL 2) | VS Code, Docker, Git y Dev Containers | [B](docs/setup-guide.md#b-vs-code-con-docker-local) |
| VS Code con Remote SSH | VS Code, Remote SSH, Dev Containers y servidor preparado | [C](docs/setup-guide.md#c-vs-code-remote-ssh) |

En las dos modalidades Codespaces, .NET y Oracle se ejecutan en GitHub. Si únicamente prefieres VS Code de escritorio, elige la segunda: no necesitas Docker ni WSL. Las alternativas local y SSH requieren infraestructura autorizada y no están validadas en todas las configuraciones.

Todos los itinerarios terminan en la [validación común](docs/setup-guide.md#d-validación-común) y la [comprobación de Git y Copilot](docs/setup-guide.md#e-git-y-github-copilot). Si puedes, completa la preparación antes de la clase y conserva el entorno detenido.

## 1. Crear tu Codespace (inicio rápido; solo modalidades cloud)

1. Abre este repositorio en GitHub y pulsa el botón verde **`< > Code`** → pestaña **Codespaces** → **`+`** (o usa este enlace directo: `https://github.com/codespaces/new?hide_repo_select=true&repo=1475506645`).
2. Si usas **"New with options"**, selecciona:
   - Branch: `main`
   - Machine: **4 cores · 16 GB RAM · 32 GB disk** (el entorno lo requiere)
3. Espera la inicialización completa: **5-20 minutos** la primera vez (descarga de Oracle y compilación). No cierres la pestaña durante el proceso; si la cierras, la inicialización continúa en segundo plano.
4. Al terminar verás el editor de VS Code en el navegador. No necesitas instalar VS Code, .NET ni Oracle en tu ordenador.

> Las contraseñas de laboratorio se generan de forma aleatoria para tu entorno (`.devcontainer/.env`, ignorado por Git). Nunca uses credenciales reales ni envíes secretos a Copilot.

## 2. Validación inicial (una vez, tras la creación)

En el terminal integrado de VS Code:

```bash
bash scripts/doctor.sh                              # comprobación del entorno (.NET, Node, Oracle)
bash scripts/smoke.sh                               # tests + API HTTP + OpenAPI + Oracle
bash scripts/sql.sh database/validation/p00.sql     # esquema y datos semilla esperados
```

Criterio de éxito: `Smoke PASS` y `PKG_CLAIMS ... VALID`. Trabaja con la API con `dotnet run --project src/Insurance.Api` (puerto 8080 privado; Oracle nunca se expone).

Antes del laboratorio P08: `bash scripts/install-cli.sh` (Copilot CLI).

## 3. Detener y reanudar

- **Detener**: abre [Tus Codespaces](https://github.com/codespaces) y selecciona *Stop codespace* en el menú del entorno. Cerrar la pestaña no garantiza una detención inmediata. El Codespace queda detenido (no consume horas de computación; el almacenamiento sigue contando para la cuota) y **conserva tus cambios**.
- **Reanudar**: vuelve a **`< > Code` → Codespaces** y abre tu Codespace.

### ⚠️ Oracle no disponible tras reanudar (ORA-50201 u ORA-12514)

Es **normal** durante los primeros 2-4 minutos: la base de datos Oracle del contenedor sigue arrancando.

1. Espera **3 minutos** sin hacer nada.
2. Comprueba con: `bash scripts/doctor.sh` (debe terminar en `Oracle OK: PKG_CLAIMS valid; policy 101 total = 1500.`).
3. Si tras unos 5 minutos sigue fallando, consulta al instructor antes de utilizar *Codespaces: Rebuild Container*. La reconstrucción puede reejecutar la inicialización y alterar datos de práctica. Guarda el trabajo antes de reconstruir.

## 4. Buenas prácticas

- **Guarda el trabajo antes de eliminar un Codespace**: publica los cambios en tu fork autorizado o conserva una copia autorizada de todos los archivos modificados y nuevos. No elimines nunca un Codespace con trabajo sin guardar. Los datos de Oracle no se conservan mediante un push de Git.
- Si tu cuenta personal dispone de 120 core-hours mensuales sin consumir, equivalen a unas **30 horas** con 4 cores. Comprueba tu cuota, almacenamiento y políticas antes de empezar. Detén el Codespace cuando no lo uses.
- Mantén **un solo Codespace activo** para este curso. Los límites de concurrencia y cuotas dependen de la cuenta y sus políticas.
- No publiques puertos de Oracle; no despliegues esta aplicación en producción.

## 5. Guía de instalación de Codespaces y VS Code

[**Guía completa de preparación del entorno (P00)**](docs/setup-guide.md): Codespaces, VS Code local con Docker y VS Code Remote SSH, validación, autenticación, guardado del trabajo y recuperación de incidencias.

## Recorrido del curso

P00 entorno · P01 completaciones · P02 chat · P03 generación · P04 refactor · P05 testing · P06 seguridad · P07 agentes · P08 CLI · P09 personalización. El curso dispone de soluciones paso a paso de P00 a P09 y de un laboratorio adicional P10 sobre Agent Skills. Consulta el [índice de soluciones](solutions/README.md) para seleccionar el checkpoint inicial y la referencia de cada ejercicio.

## Documentación

- [P00: guía del alumno](labs/P00/README.md)
- [P01: completaciones y NES](labs/P01/README.md)
- [P02: Chat y gestión del contexto](labs/P02/README.md)
- [P03: Generación, documentación y validación de API y PL/SQL](labs/P03/README.md)
- [P04: Refactorización y modernización sin regresiones](labs/P04/README.md)
- [P05: Testing, casos límite y diagnóstico](labs/P05/README.md)
- [P06: Desarrollo seguro asistido por Copilot](labs/P06/README.md)
- [P07: Planificación y supervisión de agentes](labs/P07/README.md)
- [P08: Copilot CLI y automatización reproducible](labs/P08/README.md)
- [P09: Personalización y extensibilidad](labs/P09/README.md)
- [Estándares de ingeniería](docs/team-standards.md)
- [Checklist de entrega objetivo](docs/release-gate.md)
- [Arquitectura](docs/architecture.md)

Contenido exclusivamente didáctico con datos ficticios: no hay soluciones privadas ni datos de clientes reales. No desplegar en producción.

## Referencia P03: resumen por póliza

`GET /policies/{id}/claims/summary` devuelve `policyId`, `claimCount`, `totalAmount` y `byStatus`. Una póliza existente sin siniestros devuelve 200 con ceros y objeto vacío; una inexistente devuelve 404 sin cuerpo. La agregación se realiza en Oracle mediante SQL parametrizado desde el repositorio de infraestructura, no mediante la función independiente `pkg_claims.total_amount`.

Con la API local activa y datos semilla de referencia, ejecuta `node scripts/validate-p03.mjs` para comprobar los cinco casos. También está disponible el script Python original si el intérprete funciona. Consulta [P03](labs/P03/README.md) para el contrato completo.
