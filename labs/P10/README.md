# P10 — Crear, usar y verificar una Agent Skill

**Ampliación opcional · 45–60 minutos**

## Escenario

El equipo Insurance Claims Platform recibe fixtures JSON con siniestros ficticios. Queremos que cada revisión siga el mismo procedimiento: validar el contrato mediante un script, revisar privacidad manualmente y devolver un informe reproducible. Una respuesta convincente del modelo no basta para certificar el resultado.

## Objetivos

- Comprender `SKILL.md`, metadatos y carga bajo demanda.
- Diseñar y activar una Skill de proyecto con referencias y un script de solo lectura.
- Comparar una petición directa con una invocación explícita y una selección automática.
- Verificar evidencias, código de salida y comportamiento ante un fallo deliberado.
- Distinguir comprobación determinista de juicio del modelo y revisión humana.

## Requisitos y límites

Lee la [guía de Agent Skills](../../docs/copilot-agent-skills.md). Trabaja con una copia del repositorio que contenga P08 de referencia y este material (P10); no cambies al checkpoint antiguo de P09, que no contiene P10. Necesitas Node.js, VS Code/Codespaces y Copilot Agent para la parte agéntica. No requiere Oracle, compilar .NET, instalar paquetes, MCP ni acceso externo. Usa solo datos ficticios. No leas `.env`, no modifiques el JSON, C#, SQL o datos de Oracle; no autorices herramientas globalmente. Si Agent no está disponible, ejecuta el script manualmente y deja pendiente la invocación real de la Skill.

## Actividades

1. En un chat nuevo pide una revisión de `data/examples/claims-demo.json` sin usar Skills ni herramientas. Anota qué afirma y qué no ha verificado.
2. Diseña la Skill `claims-fixture-review` con nombre, descripción, procedimiento, límites y formato de salida. Usa las plantillas inactivas de este directorio como punto de comparación. Activa una versión revisada bajo `.github/skills/claims-fixture-review/` sin sobrescribir trabajo previo.
3. Lee el recurso `references/checklist.md` y el script `scripts/review-fixture.mjs`. Explica qué reglas verifica el script y cuáles requieren una persona. Verifica que solo lee un archivo fijo del workspace, sin red ni escrituras.
4. Comprueba descubrimiento en una sesión nueva Copilot/Agent. Invoca explícitamente la Skill (mediante el menú `/` cuando exista) y verifica su carga, el recurso consultado y la ejecución del comando con aprobación manual. Repite con una petición natural en otra sesión y comprueba si el agente la selecciona automáticamente.
5. Ejecuta el camino normal y el fallo controlado `--negative-demo`. La simulación cambia una fecha en memoria; no altera el JSON. Comprueba el código de salida y que no se declara éxito ante un fallo.
6. Revisa `git diff` y `git status --short`. Conserva solo personalizaciones revisadas. Si la Skill es útil para el equipo, su directorio completo puede versionarse en una rama autorizada.

## Criterios de aceptación

- Skill localizada y, si el cliente lo permite, carga observada.
- Validación normal devuelve 0 y `SKILL FIXTURE PASS` con la referencia P08 intacta.
- Validación negativa devuelve 1 y `SKILL FIXTURE FAIL`, indicando comunicación anterior al incidente.
- Informe distingue ejecución, evidencia y revisión manual de privacidad; no confunde PASS con ausencia de PII.
- Ningún cambio en aplicación, base de datos o fixture JSON; no se ejecutaron herramientas fuera del alcance.
- Selección automática no observada o función bloqueada se documenta como tal, sin forzar ni declarar éxito.

[Solución paso a paso, con prompts y comandos](SOLUTION.md).
