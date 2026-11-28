# P00 — Guía de preparación del entorno de desarrollo

**Curso:** GitHub Copilot, .NET, APIs y Oracle PL/SQL  
**Proyecto:** Insurance Claims Platform  
**Versión:** 1.1 · 28/11/2026

El objetivo es disponer de un entorno listo para trabajar con GitHub Copilot, .NET y Oracle, sin instalar manualmente los componentes de la aplicación.

**Elige un único itinerario de la tabla. No tienes que realizar las cuatro instalaciones.** Después sigue los apartados comunes D y E y continúa con P00. Consulta F para guardar y detener el entorno y G si aparece una incidencia.

Si preparas el entorno antes de la clase, deténlo al acabar las comprobaciones y conserva el mismo entorno para la siguiente sesión. No es necesario instalar Copilot CLI todavía.

## 0. Antes de empezar

- [Repositorio de alumnos](https://github.com/pacosepulveda/github-copilot-dotnet-oracle-student-labs).
- Cuenta GitHub y acceso autorizado a Copilot. La licencia de Copilot y la cuota de Codespaces son independientes.
- Conexión a Internet y permisos corporativos correspondientes.
- Usa exclusivamente datos ficticios. No compartas secretos, tokens, contraseñas ni código real de producción con Copilot. No adjuntes .devcontainer/.env ni la salida de env o printenv. Ocultar un archivo en VS Code o ignorarlo en Git no impide necesariamente que un agente lo lea.

### Elige cómo trabajar

| Modalidad | Dónde se ejecutan .NET y Oracle | Qué necesitas | Instrucciones |
|---|---|---|---|
| A1 — Codespaces en navegador (recomendada) | GitHub | Navegador y acceso a GitHub | [Crear y abrir el Codespace](#a1-crear-el-entorno) → [terminal](#a2-abrir-la-terminal) → D |
| A3 — Codespaces en VS Code de escritorio | GitHub | VS Code y extensión GitHub Codespaces | [Conectar VS Code al Codespace](#a3-codespaces-desde-vs-code-de-escritorio) → D |
| B — VS Code con Docker local | Tu equipo Linux x86-64 o Windows con WSL 2 | VS Code, Git, Docker y Dev Containers | [Preparación local](#b-vs-code-con-docker-local) → D |
| C — VS Code Remote SSH | Servidor Linux x86-64 autorizado | VS Code, Remote SSH, Dev Containers y acceso SSH | [Preparación remota](#c-vs-code-remote-ssh) → D |

**Si solo quieres utilizar VS Code de escritorio, elige A3:** no necesitas instalar Docker, WSL ni Oracle en tu ordenador. A1 y A3 son dos interfaces del mismo Codespace; no crees uno distinto para cada una.

**Alcance de validación:** se ha comprobado el aprovisionamiento limpio de este repositorio público en Codespaces con sus pruebas de aplicación y base de datos. A3 utiliza ese mismo entorno remoto, aunque no se ha ensayado cada cliente de escritorio. Las modalidades B y C son alternativas que requieren un host compatible y autorizado; no se garantiza el funcionamiento de todas las instalaciones locales ni se ha probado la versión definitiva en todos esos entornos. Si tu equipo no cumple los requisitos, elige A1 o A3.

**Antes de elegir Codespaces:** comprueba [Billing and licensing](https://github.com/settings/billing) y tus [Codespaces existentes](https://github.com/codespaces). Si tienes 120 core-hours disponibles, una máquina de 4 cores consume 4 core-hours por hora activa (30 horas teóricas). El almacenamiento tiene cuota independiente y puede seguir consumiéndose con el entorno detenido. No presupongas que tu licencia de Copilot incluye computación. Consulta a TI si utilizas una cuenta gestionada.

Para B y C, el entorno declara 4 CPU, 16 GB de RAM y 32 GB de almacenamiento disponibles para Docker. Deja margen adicional para el SO y las imágenes. Para ARM u otras arquitecturas no validadas, utiliza Codespaces. No necesitas instalar .NET, Node ni Oracle directamente.

## A. GitHub Codespaces

### A1. Crear el entorno

1. Inicia sesión en GitHub con tu cuenta autorizada.
2. Abre el [repositorio del curso](https://github.com/pacosepulveda/github-copilot-dotnet-oracle-student-labs). Para empezar P00 no necesitas un fork. Si tu política permite forks, puedes crear uno con **Fork → Create fork** y seleccionar la rama de inicio indicada. GitHub también puede vincular el Codespace a un fork al realizar un commit o push desde un repositorio público sin permiso de escritura. Si no se permite publicar tus cambios, sigue el procedimiento de conservación del apartado F.
3. Pulsa **Code → Codespaces → New with options** (puede estar en el menú de tres puntos). También puedes usar el [enlace directo de creación](https://github.com/codespaces/new?hide_repo_select=true&repo=1475506645) para el repositorio original.
4. Selecciona la rama `main` (o la indicada por el instructor), máquina de **4 cores / 16 GB RAM / 32 GB disco** y la configuración Dev Container del proyecto.
5. Pulsa **Create codespace**. La primera creación puede requerir aproximadamente 5–20 minutos. Se descargan imágenes, se prepara Oracle, se compila y se ejecutan pruebas automáticamente. Espera la finalización del bootstrap.
6. Si aparece un error de cuota, permisos o políticas, avisa al instructor. No autorices gastos adicionales sin permiso. Mantén un solo Codespace activo para este curso.

### A2. Abrir la terminal

En el editor del navegador, **Terminal → New Terminal**:

```bash
whoami
id
pwd
git status --short
git branch --show-current
test -w . && echo "Escritura OK" || echo "Sin permisos de escritura"
```

El usuario previsto es `vscode` y la ruta configurada dentro del contenedor es `/workspaces/github-copilot-dotnet-oracle-labs` (conserva ese nombre aunque el repositorio público se llame student-labs). No necesitas ejecutar Reopen in Container.

Si trabajas desde el navegador, **continúa en [D — Validación común](#d-validación-común)**.

### A3. Codespaces desde VS Code de escritorio

Esta modalidad sirve también en macOS, siempre que VS Code y la conexión al servicio sean compatibles. El hardware local no necesita ejecutar Oracle ni Docker.

1. Instala [Visual Studio Code](https://code.visualstudio.com/download), si aún no lo tienes.
2. En VS Code abre Extensions (Ctrl+Shift+X en Windows/Linux; Cmd+Shift+X en macOS). Busca e instala [GitHub Codespaces](https://marketplace.visualstudio.com/items?itemName=GitHub.codespaces).
3. Si todavía no tienes Codespace, sigue A1. No crees otro si ya tienes uno para el curso.
4. Abre [Tus Codespaces](https://github.com/codespaces) en el navegador, localiza el entorno, abre su menú de tres puntos y elige **Open in Visual Studio Code**. Si el navegador solicita abrir VS Code, confirma. Alternativamente, en VS Code abre la paleta F1, busca **Codespaces: Connect to Codespace** y selecciona el entorno.
5. Autentícate con la misma cuenta GitHub. Espera la conexión y la instalación de extensiones remotas.
6. Comprueba el indicador remoto de VS Code: debe identificar tu Codespace. Abre una terminal integrada y ejecuta los comandos de A2.

No clones el repositorio en el portátil ni ejecutes Reopen in Container para esta modalidad. Los ficheros, el terminal, Docker y Oracle están en GitHub. Cerrar el editor local no detiene necesariamente el Codespace.

**Continúa en [D — Validación común](#d-validación-común).**

## B. VS Code con Docker local

Consulta a TI antes de instalar software en un equipo corporativo. Si no dispones de permisos o no tienes Docker operativo, usa A1/A3. **No es necesario instalar Docker durante la clase.** En Windows utiliza WSL 2 y contenedores Linux; en Linux usa un host x86-64. macOS con Docker local y ARM no se han validado para este curso: utiliza Codespaces o un servidor remoto compatible.

### B1. Windows con WSL 2

Instala [VS Code](https://code.visualstudio.com/download). Desde PowerShell:

```powershell
wsl --status
wsl --list --verbose
```

Si WSL no está instalado y tienes autorización, desde PowerShell como administrador:

```powershell
wsl --install -d Ubuntu
```

Reinicia si se solicita, abre Ubuntu y crea el usuario. Comprueba que la distribución utiliza WSL 2 con `wsl --list --verbose`. Si ya dispones de una distribución autorizada, reutilízala; no necesitas crear otra.

Instala [Docker Desktop](https://docs.docker.com/desktop/setup/install/windows-install/) con backend WSL 2 y activa la integración de Ubuntu en Settings → Resources → WSL Integration. Utiliza contenedores Linux. Comprueba las [condiciones de licencia de Docker Desktop](https://docs.docker.com/subscription-billing/desktop-license/) para tu organización antes de instalarlo.

Instala las extensiones [WSL](https://marketplace.visualstudio.com/items?itemName=ms-vscode-remote.remote-wsl) y [Dev Containers](https://marketplace.visualstudio.com/items?itemName=ms-vscode-remote.remote-containers).

### B2. Linux/WSL: verificar y clonar

En Windows abre Ubuntu (WSL), no PowerShell. Instala Git, OpenSSL y certificados si faltan en Ubuntu/Debian y tienes permisos:

```bash
sudo apt update
sudo apt install -y git openssl ca-certificates
```

En Linux nativo utiliza [Docker Engine](https://docs.docker.com/engine/install/) con Docker Compose, Git, Bash y OpenSSL, instalados y autorizados; no necesitas WSL. Instala Dev Containers en VS Code.

Verifica:

```bash
git --version
openssl version
docker version
docker compose version
docker info --format 'CPU={{.NCPU}} RAM(bytes)={{.MemTotal}}'
```

Docker debe mostrar cliente y servidor. Verifica también el espacio libre del disco de Docker (en Docker Desktop, revisa su configuración de almacenamiento; en Linux, consulta `docker info` y `df -h` en la ubicación de sus datos). Debes disponer de los recursos indicados, no solo tenerlos instalados en el equipo. Si faltan permisos, consulta al administrador; no cambies el socket a permisos inseguros. Clona el repositorio (usa la URL de tu fork si vas a hacer push):

```bash
mkdir -p ~/training
cd ~/training
git clone https://github.com/pacosepulveda/github-copilot-dotnet-oracle-student-labs.git
cd github-copilot-dotnet-oracle-student-labs
git switch main
code .
```

En WSL guarda el clon bajo tu directorio Linux, no bajo /mnt/c. Si ya existe un clon, revisa su estado y remoto antes de reutilizarlo. Si `code .` no funciona, abre VS Code en Windows, pulsa F1 → **WSL: Connect to WSL** y abre la carpeta Linux del clon. En Linux nativo abre la carpeta con File → Open Folder.

### B3. Abrir el Dev Container

1. Comprueba que VS Code tiene abierta la raíz del repositorio (contiene .devcontainer).
2. En Windows, comprueba que la ventana está conectada a WSL.
3. Pulsa Ctrl+Shift+P (F1) → **Dev Containers: Reopen in Container**.
4. Si VS Code solicita confianza, verifica el origen del repositorio antes de aceptarla.
5. Espera a que termine el bootstrap. Ante un aviso de recursos insuficientes, consulta al instructor.

### B4. Verificar

El indicador remoto debe mostrar **Dev Container: Insurance Claims Platform** o equivalente.

```bash
whoami
id
pwd
test -w . && echo "Escritura OK" || echo "Sin permisos de escritura"
```

Usuario vscode, ruta /workspaces/github-copilot-dotnet-oracle-labs y Escritura OK. Si todavía estás en el host, revisa el paso anterior.

**Continúa en [D — Validación común](#d-validación-común).**

## C. VS Code Remote SSH

El administrador debe facilitar un servidor Linux autorizado, con Docker, Git, Bash, OpenSSL y recursos suficientes, y un entorno aislado para cada alumno. No compartas volúmenes Oracle ni credenciales.

1. Instala [Remote - SSH](https://marketplace.visualstudio.com/items?itemName=ms-vscode-remote.remote-ssh) y [Dev Containers](https://marketplace.visualstudio.com/items?itemName=ms-vscode-remote.remote-containers).
2. Pulsa Ctrl+Shift+P → **Remote-SSH: Connect to Host...**. Introduce usuario@servidor sustituyendo ambos valores por los asignados. Verifica la huella SSH con el administrador. Si usas claves, entrega solo la pública.
3. En el terminal SSH verifica Docker y clona el repositorio como en B2, salvo que el administrador haya preparado ya un clon. Los comandos de instalación de WSL y Docker Desktop no corresponden a esta modalidad. El servidor debe disponer de Docker Engine y Compose ya operativos.
4. Abre la raíz del repositorio remoto mediante File → Open Folder o code . desde esa carpeta.
5. Pulsa Ctrl+Shift+P → **Dev Containers: Reopen in Container**. Instala la extensión en el contexto remoto si se solicita.
6. Espera el bootstrap y ejecuta las comprobaciones B4.

El indicador SSH por sí solo no significa que estés dentro del contenedor. No necesitas Docker ni WSL en el portátil.

**Continúa en [D — Validación común](#d-validación-común).**

## D. Validación común

Este apartado es obligatorio para las cuatro modalidades. Ejecuta los comandos **uno a uno en la terminal integrada del entorno de desarrollo**, no en PowerShell, ni en una terminal SSH del host, ni en una terminal WSL fuera del contenedor. Antes de empezar, comprueba que estás en la raíz del proyecto con `pwd` y `test -f Insurance.slnx && echo "Repositorio OK"`. Si alguno falla, no continúes hasta revisar la incidencia.

```bash
bash scripts/doctor.sh
bash scripts/smoke.sh
bash scripts/sql.sh database/validation/p00.sql
```

Resultados esperados:

- SDK .NET 10 y Node 22.
- Oracle OK: PKG_CLAIMS valid; policy 101 total = 1500.
- Smoke PASS: Oracle, tests, HTTP, OpenAPI and 404.
- Cuatro pólizas (101–104), tres siniestros (1001–1003), total global 1750 y total de póliza 101 igual a 1500.
- PKG_CLAIMS PACKAGE y PACKAGE BODY en estado VALID.

P00 comprueba el estado semilla inicial. Después de modificar los datos en otros laboratorios, no asumas que todos esos valores siguen siendo iguales.

Opcionalmente, revisa la auditoría de dependencias:

```bash
dotnet list Insurance.slnx package --vulnerable --include-transitive
```

En la versión validada no se detectaron paquetes vulnerables conocidos. Los avisos pueden cambiar a medida que se publican nuevas vulnerabilidades. No actualices las dependencias unilateralmente.

### D1. Ejecutar la API

```bash
dotnet run --project src/Insurance.Api
```

Abre otra terminal dentro del contenedor:

```bash
curl -fsS http://localhost:8080/health
curl -fsS http://localhost:8080/claims/1001
curl -fsS http://localhost:8080/openapi/v1.json
```

El siniestro 1001 debe tener policyId 101 y amount 500. Usa la pestaña Ports de VS Code para abrir el puerto 8080 en el navegador cuando lo necesites; conserva la visibilidad privada. No publiques Oracle. Detén la API con Ctrl+C. El smoke usa el puerto interno 18080 y lo libera.

## E. Git y GitHub Copilot

### E1. Identidad Git (especialmente VS Code local/SSH)

```bash
git config user.name
git config user.email
```

Si faltan datos, configura tu identidad en el repositorio (sustituye los ejemplos):

```bash
git config user.name "Tu nombre"
git config user.email "TU_CORREO_GITHUB"
```

Puedes usar el correo noreply de [GitHub Settings → Emails](https://github.com/settings/emails) para proteger tu privacidad. Esto identifica tus commits, no autentica el push. Si necesitas autenticarte utiliza el flujo autorizado de VS Code/GitHub. Nunca introduzcas tokens en URLs, archivos o prompts.

### E2. Copilot

1. Abre la vista Chat de VS Code. Comprueba que las extensiones Copilot y C# del entorno están disponibles.
2. Inicia sesión con la cuenta autorizada si se solicita. Una cuenta GitHub no garantiza acceso a todos los modelos o modalidades.
3. Abre src/Insurance.Api/Program.cs y database/packages/pkg_claims.sql.
4. En modo Ask, si está disponible, pregunta:

   > Explica qué devuelve el endpoint de siniestros y cómo calcula Oracle el total de la póliza 101. Indica los archivos en los que te basas y qué afirmaciones no puedes confirmar. No modifiques archivos ni muestres credenciales.

5. Contrasta la respuesta con el código y la consulta ejecutada. Localiza las completaciones inline, Chat y Agent Mode si están habilitados. No eludas políticas corporativas.
6. Antes de P08, instala Copilot CLI con `bash scripts/install-cli.sh` siguiendo la guía del laboratorio. No es requisito para P00.

### Checklist de preparación

- [ ] Estoy dentro del Dev Container, en la rama indicada y con permisos de escritura.
- [ ] Doctor y smoke terminan correctamente.
- [ ] SQL confirma los datos iniciales y los objetos PL/SQL válidos.
- [ ] He comprobado la API.
- [ ] Copilot Chat responde con mi identidad autorizada.
- [ ] Conozco las modalidades disponibles y no he compartido secretos.

Si todas las comprobaciones son correctas, el entorno está preparado. Continúa con [P00 — Incorporación al equipo](../labs/P00/README.md) cuando lo indique el instructor. Si estás preparando el entorno antes de clase, sigue F2 o F3 para detenerlo sin perder tu trabajo.

## F. Guardar, detener y limpiar

### F1. Guardar el trabajo

```bash
git status --short
git branch --show-current
git remote -v
```

Trabaja en la rama indicada por el instructor. Ejemplo, solo si vas a empezar una rama nueva y estás en el checkpoint correcto:

```bash
git switch -c trabajo/p01
git add ruta/del/archivo-modificado
git diff --cached
git commit -m "Complete P01 exercise"
```

Sustituye la ruta por los archivos que hayas modificado. Si ya existe la rama, usa git switch trabajo/p01. Para publicar en tu propio fork autorizado y tras revisar el remoto:

```bash
git push -u origin trabajo/p01
```

No intentes escribir en el repositorio original sin autorización. Si trabajas con un fork, recuerda que los laboratorios se publicarán progresivamente. Cuando el instructor anuncie un nuevo checkpoint, sigue sus instrucciones de sincronización; un fork no se actualiza necesariamente por sí solo. No ejecutes reset --hard, clean ni sobrescribas ramas con trabajo pendiente. Si no puedes hacer push, conserva una copia autorizada del trabajo (incluidos archivos nuevos) antes de borrar nada. Nunca publiques secretos, archivos .env ni código no autorizado. Git no guarda por sí solo el estado de Oracle: conserva por separado los scripts y evidencias necesarios.

### F2. Codespaces: parar, reanudar, eliminar

Ve a [Tus Codespaces](https://github.com/codespaces). Usa el menú del Codespace → **Stop codespace** para detenerlo. Cerrar la pestaña no garantiza que se detenga inmediatamente. La computación se detiene, pero el almacenamiento puede seguir contando para la cuota.

Reabre el mismo Codespace para continuar. Oracle puede necesitar varios minutos de arranque. Espera unos 3 minutos y ejecuta doctor. Si sigue fallando tras unos 5 minutos, consulta al instructor antes de reconstruir. Un Rebuild Container puede reejecutar el bootstrap y alterar datos de práctica.

**Delete** elimina el entorno y su estado local, incluido el Oracle del laboratorio. No elimines un Codespace con trabajo sin guardar. Si el entorno recién creado falla y no contiene trabajo, el instructor puede indicarte que lo elimines y crees otro desde la rama correcta. Mantén un único Codespace de trabajo.

### F3. VS Code local/SSH: detener

Cierra la ventana remota. La configuración shutdownAction: stopCompose permite que VS Code detenga los servicios al cerrar cuando corresponda. Comprueba desde el host Linux/WSL/SSH con docker ps. Detener no borra el clon ni el volumen Oracle.

### F4. VS Code local/SSH: reiniciar completamente (opcional, destructivo)

Solo para un entorno propio y cuando quieras descartar los datos de Oracle. Guarda antes todo lo necesario. En infraestructura compartida pide al administrador que realice la limpieza.

Cierra VS Code. Desde el host, en la raíz de tu clon, identifica tu proyecto Compose:

```bash
docker compose ls --all
docker ps -a --filter label=com.docker.compose.service=workspace --format '{{.Names}} | {{.Label "com.docker.compose.project"}} | {{.Label "devcontainer.local_folder"}}'
```

Sustituye NOMBRE_EXACTO por el proyecto que corresponde exclusivamente a tu clon; si no puedes identificarlo, detente:

```bash
PROJECT='NOMBRE_EXACTO'
docker ps -a --filter "label=com.docker.compose.project=$PROJECT"
docker volume ls --filter "label=com.docker.compose.project=$PROJECT"
```

Verifica que son únicamente tus recursos. Si quieres borrarlos definitivamente:

```bash
docker compose -p "$PROJECT" -f .devcontainer/compose.yaml down --volumes
```

Esto elimina los contenedores y volúmenes del proyecto, incluidos los datos Oracle. No uses docker system prune ni docker volume prune. Las imágenes y el clon Git permanecen. Si necesitas código limpio, conserva el clon anterior hasta verificar tu copia y crea uno nuevo desde la rama indicada. No borres .devcontainer/.env mientras exista la BD asociada. Abre el clon mediante Reopen in Container y repite D. En entornos dedicados, el administrador puede ofrecer una restauración de snapshot.

## G. Resolución de problemas

| Síntoma | Acción |
|---|---|
| Reopen in Container no aparece | Instala Dev Containers y abre la raíz del proyecto en el contexto correcto. |
| Docker no responde | Comprueba servicio, permisos y, en Windows, integración WSL. |
| initializeCommand falla | Comprueba Bash y OpenSSL en el host Linux/WSL. |
| Stopping codespace o bootstrap fallido | Consulta el log de creación, guarda la evidencia sin secretos e informa al instructor. Comprueba cuota y entornos activos. No recrees si hay trabajo sin guardar. |
| ORA-50201 / ORA-12514 tras reanudar | Espera unos 3 minutos, ejecuta doctor y consulta al instructor si persiste. |
| ORA-00959 durante bootstrap | El entorno validado crea CLAIMS_DATA automáticamente. Informa al instructor si falla; no cambies tablespaces, imágenes ni credenciales por tu cuenta. |
| Permission denied | Verifica whoami, id, propiedad del clon y permisos; no uses chmod -R 777. |
| Node no disponible | Comprueba que has abierto el Dev Container completo, no únicamente Compose. |
| NU1605 o NU1902/NU1903 | Verifica rama y registra el aviso. No cambies versiones unilateralmente. |
| API no accesible | Comprueba proceso, puerto 8080 y reenvío privado. |
| Copilot no responde | Revisa cuenta, licencia, red y políticas de organización. |
| Copilot CLI no instalada | No es necesaria hasta P08. |

En VS Code, busca **Dev Containers: Show Container Log** si está disponible. En Codespaces consulta los registros de creación. Comparte únicamente la fase, el error y los fragmentos pertinentes, sin secretos ni datos privados.

## H. Qué hace el entorno

| Archivo | Función |
|---|---|
| .devcontainer/devcontainer.json | Define workspace, extensiones, features Node/SSH, puerto y ciclo de vida. |
| .devcontainer/Dockerfile | Construye la imagen de desarrollo .NET 10 y configura el usuario. |
| .devcontainer/compose.yaml | Define workspace, Oracle, red interna y volumen persistente. |
| .devcontainer/init-env.sh | Genera credenciales aleatorias de laboratorio si aún no existen. |
| scripts/bootstrap.sh | Restaura, compila, prueba e inicializa Oracle. |
| scripts/doctor.sh y scripts/smoke.sh | Verifican el entorno y su funcionamiento. |

Reopen in Container cambia el entorno donde se ejecutan terminal, herramientas y extensiones remotas. El código se monta desde el clon; Oracle reside en un volumen independiente. En Remote SSH el trabajo pesado se realiza en el servidor, no en el portátil.

## Referencias

- [Abrir un Codespace existente](https://docs.github.com/es/codespaces/developing-in-a-codespace/opening-an-existing-codespace)
- [Control de versiones en Codespaces](https://docs.github.com/en/codespaces/developing-in-a-codespace/using-source-control-in-your-codespace)
- [Crear un Codespace](https://docs.github.com/en/codespaces/developing-in-a-codespace/creating-a-codespace-for-a-repository)
- [Ciclo de vida de Codespaces](https://docs.github.com/en/codespaces/about-codespaces/understanding-the-codespace-lifecycle)
- [Dev Containers](https://code.visualstudio.com/docs/devcontainers/containers)
- [VS Code WSL](https://code.visualstudio.com/docs/remote/wsl)
- [VS Code Remote SSH](https://code.visualstudio.com/docs/remote/ssh)
- [Docker y WSL](https://docs.docker.com/desktop/features/wsl/)
