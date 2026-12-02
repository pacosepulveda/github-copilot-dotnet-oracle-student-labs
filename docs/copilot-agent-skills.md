# Agent Skills en GitHub Copilot

Guía de ampliación · Insurance Claims Platform · diciembre de 2026

## 1. Qué es una Skill

Una Agent Skill es un procedimiento reutilizable que enseña a un agente a realizar una tarea especializada. Está definida en un directorio con un archivo `SKILL.md` y, opcionalmente, referencias, ejemplos, plantillas o scripts. No es un modelo nuevo, una licencia, una integración de datos ni un mecanismo que garantice por sí solo el cumplimiento de reglas.

Ejemplos de ingeniería: revisar código Oracle, comprobar pruebas de un endpoint, preparar un informe de revisión, validar un fixture sintético o revisar una migración antes de ejecutarla.

La diferencia frente a escribir un prompt cada vez es que el conocimiento del procedimiento se versiona junto al proyecto. El equipo puede revisarlo, probar sus recursos y reutilizarlo sin repetir todas las instrucciones.

## 2. Skill, instrucciones, prompt, agente y MCP

| Mecanismo | Finalidad | Activación | Ejemplo |
|---|---|---|---|
| Instrucciones personalizadas | Reglas y convenciones generales del equipo | Persistente o por ruta, según configuración | No registrar secretos; parametrizar SQL |
| Prompt file | Petición reutilizable y parametrizable | Invocación explícita en harness compatible | Revisar un endpoint |
| Agent Skill | Procedimiento especializado con recursos | Selección explícita o descubrimiento según relevancia | Validar fixture, ejecutar script y elaborar informe |
| Agente personalizado | Rol y configuración del agente | Selección del agente, según cliente | Revisor de seguridad |
| MCP | Exponer herramientas o recursos de otros sistemas | Llamada a herramienta autorizada | Consultar un snapshot de esquema |

Estas capacidades se complementan. Una Skill puede describir cómo utilizar una herramienta, pero no concede acceso a ella. Un MCP no define por sí mismo el método de trabajo. Las instrucciones y Skills son indicaciones para un modelo, no controles de seguridad infalibles.

En las versiones de VS Code documentadas en noviembre de 2026, el harness Copilot utiliza Skills para flujos reutilizables; el harness Local, que permite prompt files, está en proceso de retirada. No presupongas que las opciones de la interfaz son idénticas entre clientes o versiones.

## 3. Estructura de una Skill de proyecto

```text
.github/
└── skills/
    └── claims-fixture-review/
        ├── SKILL.md
        ├── references/
        │   └── checklist.md
        └── scripts/
            └── review-fixture.mjs
```

Para el harness Copilot en VS Code, `.github/skills/` es una ubicación de proyecto soportada. Las Skills personales pueden residir en `~/.copilot/skills/`; las rutas admitidas varían según cliente. Para compartir una Skill con el equipo, versiona su directorio completo en el repositorio autorizado.

Ejemplo mínimo:

```markdown
---
name: oracle-review
description: Revisa consultas y paquetes Oracle SQL y PL/SQL; úsala cuando se solicite una revisión estática de persistencia.
---

# Procedimiento

1. Identifica el archivo y los símbolos relevantes.
2. Revisa NULL, fechas, parámetros, transacciones y errores.
3. Presenta evidencia, riesgo y prueba recomendada.

No edites archivos ni ejecutes SQL.
```

`name` y `description` identifican la Skill; utiliza un nombre en minúsculas con guiones, coherente con el directorio, y una descripción concreta que indique cuándo debe utilizarse. El cuerpo Markdown describe el procedimiento, restricciones, recursos y resultado esperado. No introduzcas secretos ni instrucciones de elevación de privilegios.

## 4. Descubrimiento y carga progresiva

1. Descubrimiento: el cliente detecta los metadatos de Skills disponibles.
2. Selección: cuando el agente considera relevante la descripción, o el usuario invoca la Skill, carga el procedimiento de `SKILL.md`.
3. Recursos: el agente consulta archivos adicionales si el procedimiento los necesita.

Que una Skill esté instalada no implica que se utilice en todas las peticiones. Un buen nombre y descripción facilitan el descubrimiento; los recursos separados evitan cargar información innecesaria en cada solicitud. La selección automática es probabilística. En clientes compatibles, escribe `/` en el chat y selecciona la Skill o solicita expresamente su nombre.

## 5. Diseñar una Skill útil

- Define una tarea concreta, entradas y salidas.
- Describe qué recursos consultar y en qué orden.
- Explicita qué no se debe hacer: editar, escribir en bases de datos, acceder a secretos o usar red cuando no haga falta.
- Usa scripts deterministas para comprobaciones que no dependen de interpretación del modelo. Define éxito, fallo y qué hacer si no se ejecutaron.
- Distingue la validación automática de la revisión humana. Una comprobación de formato no demuestra ausencia de datos personales, autorización ni seguridad global.
- Mantén los recursos breves, utiliza referencias relativas y prueba tanto el camino correcto como uno incorrecto. Evita duplicar reglas globales en cada Skill.

## 6. Uso en VS Code, Codespaces y CLI

En un workspace de VS Code que use el harness Copilot, abre el editor de personalizaciones de agentes (busca `Chat: Open Customizations` en la paleta si está disponible), comprueba la Skill y crea una sesión nueva. Usa el modo Agent con aprobación manual. En el menú `/`, selecciona el nombre si se muestra. Si no aparece, solicita que use la Skill por su nombre y verifica evidencia de carga; escribir el nombre no garantiza que se haya cargado.

En Codespaces, las Skills de proyecto son archivos del workspace remoto. Comprueba el cliente, harness y extensiones utilizados. No necesitas instalar una herramienta externa para leer una Skill Markdown. El acceso a Agent, herramientas, modelos o CLI puede depender de cuenta, cuota, política y versión. No fuerces opciones que no estén disponibles en Copilot Free.

Copilot CLI también admite Agent Skills. Si ya está instalado y autenticado, revisa su ayuda y documentación de la versión antes de utilizar comandos de gestión; comienza en la raíz y mantén aprobación manual. P10 se centra en VS Code/Codespaces; CLI es una extensión opcional, no condición de éxito.

## 7. Seguridad y verificación

Una Skill descargada puede incluir instrucciones engañosas, scripts, dependencias o accesos externos. Revisa todo el directorio antes de activarlo. No autorices herramientas globalmente ni utilices permisos amplios para compensar errores. Verifica rutas y argumentos antes de ejecutar comandos; no ejecutes scripts de una fuente no revisada. Las restricciones del texto no reemplazan aislamiento, permisos, revisión de código ni validación de entradas.

Para evaluar el funcionamiento, conserva: Skill detectada, evidencia de carga si está disponible, archivo de referencia utilizado, herramienta realmente ejecutada, código de salida, resultado y limitaciones. Si no se puede observar la carga, registra esa limitación. Una respuesta coherente sin ejecución no equivale a un PASS.

## 8. Ejercicios

- [P09: personalización y extensibilidad](../solutions/P09.md), revisión estática `oracle-review`.
- [P10: Skill con recursos y validación ejecutable](../labs/P10/README.md).
- [Solución P10](../labs/P10/SOLUTION.md).

## Documentación oficial

- [GitHub: Agent Skills](https://docs.github.com/es/copilot/concepts/customizations/agent-skills)
- [VS Code: Use Agent Skills](https://code.visualstudio.com/docs/agent-customization/agent-skills)
- [VS Code: Agent Skills reference](https://code.visualstudio.com/docs/agents/reference/agent-skills-reference)
- [GitHub: Skills en Copilot CLI](https://docs.github.com/es/copilot/how-tos/copilot-cli/customize-copilot/add-skills)
- [VS Code: migración al harness Copilot](https://code.visualstudio.com/docs/agent-customization/migrate-customizations)
