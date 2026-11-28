# GitHub Copilot — .NET, APIs y Oracle PL/SQL (laboratorios del alumno)

Insurance Claims Platform, escenario ficticio para formación. Baseline **P00 validada** (tag `course-start-v1.0.0`).

## 1. Crear tu Codespace

1. Abre este repositorio en GitHub y pulsa el botón verde **`< > Code`** → pestaña **Codespaces** → **`+`** (o usa este enlace directo: `https://github.com/codespaces/new?hide_repo_select=true&repo=1475506645`).
2. Si usas **"New with options"**, selecciona:
   - Branch: `main`
   - Machine: **4 cores · 16 GB RAM · 32 GB disk** (el entorno lo requiere)
3. Espera la inicialización completa: **5-20 minutos** la primera vez (descarga de Oracle y compilación). No cierres la pestaña durante el proceso; si la cierras, la inicialización continúa en segundo plano.
4. Al terminar verás el editor de VS Code en el navegador. No necesitas instalar VS Code, .NET ni Oracle en tu ordenador.

> Las contraseñas de laboratorio se generan de forma aleatoria para tu Codespace (`.devcontainer/.env`, ignorado por Git). Nunca uses credenciales reales ni envíes secretos a Copilot.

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

- **Detener**: cierra la pestaña o VS Code → Command Palette → *Codespaces: Stop Codespace*. El Codespace queda detenido (no consume horas) y **conserva tus cambios**.
- **Reanudar**: vuelve a **`< > Code` → Codespaces** y abre tu Codespace.

### ⚠️ Oracle no disponible tras reanudar (ORA-50201 u ORA-12514)

Es **normal** durante los primeros 2-4 minutos: la base de datos Oracle del contenedor sigue arrancando.

1. Espera **3 minutos** sin hacer nada.
2. Comprueba con: `bash scripts/doctor.sh` (debe terminar en `Oracle OK: PKG_CLAIMS valid; policy 101 total = 1500.`).
3. Si tras 5 minutos sigue fallando: Command Palette → *Codespaces: Rebuild Container* (esto reejecuta la inicialización; los ficheros de tu workspace **no** se pierden, pero los datos de práctica que hayas creado en la BD vuelven al estado semilla).

## 4. Buenas prácticas

- **Guarda y empuja tu trabajo antes de eliminar un Codespace**: *no elimines nunca un Codespace con trabajo sin guardar*. Push de tus cambios antes de borrar nada (los ficheros no empujados se perderían).
- La cuota gratuita incluye 120 core-hours/mes: con la máquina de 4 cores son unas **30 horas** de laboratorio. Detén el Codespace cuando no lo uses.
- Máximo **2 Codespaces simultáneos** por cuenta de GitHub.
- No publiques puertos de Oracle; no despliegues esta aplicación en producción.

## 5. Guía de instalación de Codespaces y VS Code

<!-- GUÍA DE INSTALACIÓN PENDIENTE: se incorporará aquí el documento Markdown oficial proporcionado por el instructor. -->

## Recorrido del curso

P00 entorno · P01 completaciones · P02 chat · P03 generación · P04 refactor · P05 testing · P06 seguridad · P07 agentes · P08 CLI · P09 personalización. Solo P00 está disponible en esta edición; los siguientes se publicarán progresivamente.

## Documentación

- [P00: guía del alumno](labs/P00/README.md)
- [Estándares de ingeniería](docs/team-standards.md)
- [Checklist de entrega objetivo](docs/release-gate.md)
- [Arquitectura](docs/architecture.md)

Contenido exclusivamente didáctico con datos ficticios: no hay soluciones privadas ni datos de clientes reales. No desplegar en producción.
