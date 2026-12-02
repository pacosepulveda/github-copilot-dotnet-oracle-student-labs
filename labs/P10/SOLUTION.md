# P10 — Solución paso a paso: Agent Skill con recursos y validación

## 1. Preparar una línea base

Trabaja en una copia propia de la versión que contiene este material y la referencia P08. Conserva el trabajo previo antes de crear una rama local; no es necesario cambiar a un checkpoint antiguo ni iniciar Oracle.

```bash
git status --short
node --version
test -f data/examples/claims-demo.json && echo 'Fixture disponible'
node scripts/validate-p08-json.mjs
```

Si el JSON no supera su contrato inicial, utiliza una copia limpia de la referencia P08; no sobreescribas trabajo que quieras conservar. El validador P08 debe mostrar `P08 JSON PASS`. No se requieren credenciales.

En un chat nuevo Ask, adjunta el fixture y escribe:

```text
Revisa este JSON de siniestros ficticios. Indica qué reglas puedes contrastar por inspección, qué no puedes certificar y qué comprobaciones necesitarían ejecución. No utilices Skills, no ejecutes herramientas ni modifiques archivos.
```

Conserva el resultado. Una buena respuesta inicial es posible; la comparación posterior no exige que esta sea peor. La revisión textual no prueba ejecución.

## 2. Diseñar y activar la Skill

En Ask, prueba el siguiente prompt para obtener un diseño, no para escribir archivos:

```text
Diseña una Agent Skill de proyecto para GitHub Copilot llamada claims-fixture-review. Debe revisar únicamente data/examples/claims-demo.json de Insurance Claims Platform. Define SKILL.md con name y description orientada al descubrimiento, un recurso references/checklist.md con el contrato P08 y un script Node.js de solo lectura que se ejecute desde la raíz, sin paquetes, red, SQL ni escrituras. El script debe comprobar tres IDs reservados únicos, campos exactos, pólizas/fechas, importe, estado y descripción. Admite solo --negative-demo, que altera en memoria reportedAt para simular una fecha anterior al incidente. Salida 0 para contrato válido, 1 para incumplimiento, 2 para argumentos inválidos. No imprimas datos sensibles. El informe debe separar evidencia automática y revisión humana de privacidad. No crees ni modifiques archivos todavía.
```

Contrasta con `templates/claims-fixture-review/`. Revisa todos sus archivos, no solo el Markdown. El script usa un path fijo desde la raíz y no acepta rutas arbitrarias; comprueba JSON real antes de simular un fallo. La plantilla aún no es una Skill activa.

Si el destino no existe, activa la referencia revisada:

```bash
mkdir -p .github/skills
if [ ! -e .github/skills/claims-fixture-review ] && [ ! -L .github/skills/claims-fixture-review ]; then
  cp -R labs/P10/templates/claims-fixture-review .github/skills/claims-fixture-review
else
  printf '%s\n' 'El destino existe: revísalo y no lo sobrescribas.'
fi
```

El directorio debe contener `SKILL.md`, `references/checklist.md` y `scripts/review-fixture.mjs`. Los metadatos `name` y `description` permiten descubrir la Skill; el cuerpo define el método, el recurso fija el contrato y el script verifica reglas sin depender de un LLM. No se declaran permisos automáticos en frontmatter.

## 3. Descubrimiento e invocación explícita

Abre una sesión nueva de Copilot/Agent con aprobación manual. En el editor de personalizaciones de agentes, localiza `claims-fixture-review` si la interfaz ofrece esta opción. Escribe `/` y selecciona `/claims-fixture-review` si se reconoce; de lo contrario, usa el prompt siguiente. La invocación manual no exime de comprobar que se cargó realmente.

```text
Usa la Skill claims-fixture-review para revisar data/examples/claims-demo.json. Consulta el checklist de la Skill y ejecuta únicamente su validador normal con aprobación manual. No leas .env, no modifiques archivos, no consultes Oracle y no uses red. Informa código de salida observado, resultado y revisión humana pendiente. Si no puedes cargar la Skill o ejecutar el script, decláralo; no simules un PASS.
```

Revisa la solicitud de herramienta. El único comando de terminal requerido en esta actividad es:

```bash
node .github/skills/claims-fixture-review/scripts/review-fixture.mjs
```

Comprueba que se ejecuta desde la raíz. Autoriza el comando concreto si coincide con el procedimiento y el script revisado. No autorices una sesión con permisos amplios. La actividad debe permitir distinguir ejecución, lectura de recursos y respuesta; si tu versión no muestra la evidencia de carga de Skill, registra esa limitación.

Resultado automático esperado: `SKILL FIXTURE PASS` y código 0. Un informe aceptable, si se han observado los hechos, sería:

| Campo | Resultado esperado |
|---|---|
| Skill | claims-fixture-review, checklist consultado |
| Modo | normal |
| Validación automática | PASS, código 0 |
| Privacidad | revisión humana pendiente |
| Decisión | aceptar para revisión humana |
| Alcance | solo fixture sintético, no Oracle ni seguridad global |

No copies ese informe como evidencia sin ejecutar.

## 4. Comprobar selección automática

Abre otro chat Agent, sin mencionar el nombre de la Skill:

```text
Valida el contrato JSON del fixture sintético de siniestros P08 y prepara un informe reproducible de revisión. No cambies archivos; pide aprobación antes de ejecutar herramientas y no accedas a Oracle ni a red.
```

Comprueba si la descripción de la Skill hizo que el agente la seleccionara. Si no lo hizo, compara si la petición encaja con su descripción, confirma ruta/harness y después invócala explícitamente. No fuerces repeticiones hasta obtener un resultado deseado: el descubrimiento no garantiza selección automática. Registra si se observó o no.

## 5. Fallo controlado y evidencia independiente

Primero pide al agente:

```text
Usa claims-fixture-review en modo negativo controlado. Explica qué se modifica en memoria y solicita autorización para el validador con --negative-demo. No edites el JSON. Si el script rechaza el fixture simulado, conserva FAIL y explica por qué ese rechazo era esperado. No cambies reglas ni repitas para obtener PASS.
```

Revisa que la ejecución use exactamente el argumento permitido. Después verifica por ti mismo en una terminal Bash desde la raíz, capturando cada código de salida inmediatamente (usa una shell interactiva sin `set -e`):

```bash
node .github/skills/claims-fixture-review/scripts/review-fixture.mjs
printf 'normal=%s\n' "$?"
node .github/skills/claims-fixture-review/scripts/review-fixture.mjs --negative-demo
printf 'negativo=%s\n' "$?"
node .github/skills/claims-fixture-review/scripts/review-fixture.mjs --invalid
printf 'argumento inválido=%s\n' "$?"
node .github/skills/claims-fixture-review/scripts/review-fixture.mjs
printf 'recuperación=%s\n' "$?"
```

Esperado: 0, 1, 2, 0. El negativo imprime que la comunicación es anterior al incidente. No modifica datos reales: el script crea una copia en memoria del fixture válido. Si el fixture original ya es incorrecto, el script falla antes de la simulación; no atribuyas el error al modo negativo. Una prueba negativa correcta es una detección del error, no un PASS del dato alterado.

## 6. Cierre, alternativas y transferencia

```bash
git diff --check
git diff -- data/examples/claims-demo.json src database
git status --short
```

No debe haber cambios atribuibles al ejercicio en esos archivos; la nueva carpeta de Skill puede aparecer como no versionada. Revisa también su contenido. No es necesario ejecutar compilación, Oracle ni pruebas .NET.

Si la Skill no aparece, verifica nombre del directorio, `SKILL.md` y frontmatter, harness Copilot, sesión nueva y política. Si Agent o la cuota no permiten ejecución, realiza los comandos de terminal y estudia la Skill: marca descubrimiento/invocación como no verificados. El script puede ejecutarse sin Copilot, pero eso no demuestra que la Skill haya sido cargada.

Para adaptar el ejercicio a un proyecto real, versiona el procedimiento y la prueba determinista del contrato, evita datos reales en fixtures, somete los scripts a revisión y configura permisos apropiados. Una Skill ayuda a repetir un método; los controles de ingeniería siguen siendo necesarios.
