# Soluciones de GitHub Copilot — .NET y Oracle

Material de consulta y autoaprendizaje de Insurance Claims Platform. Los enunciados originales se conservan; estas guías permiten resolverlos de manera independiente. No es necesario reproducir las mismas palabras ni el mismo código generado por un modelo: se evalúan contratos, pruebas, seguridad y evidencias.

| Práctica | Solución | Inicio público | Referencia pública |
|---|---|---|---|
| P00 | [Preparación y verificación del entorno](P00.md) | [`289812e`](https://github.com/pacosepulveda/github-copilot-dotnet-oracle-student-labs/tree/289812e78391208de2f0f468bd09dd8e7da8847d) | Validación del entorno |
| P01 | [Completaciones y Next Edit Suggestions](P01.md) | [`7ea13dc`](https://github.com/pacosepulveda/github-copilot-dotnet-oracle-student-labs/tree/7ea13dcefedff40e8e861233a7f767c56d0392ac) | [`3930190`](https://github.com/pacosepulveda/github-copilot-dotnet-oracle-student-labs/tree/393019008afeaecb67c2e26909ab9944a8433ec1) |
| P02 | [Chat, prompts y gestión del contexto](P02.md) | [`3930190`](https://github.com/pacosepulveda/github-copilot-dotnet-oracle-student-labs/tree/393019008afeaecb67c2e26909ab9944a8433ec1) | [`e1749b3`](https://github.com/pacosepulveda/github-copilot-dotnet-oracle-student-labs/tree/e1749b37dd81b7ed8b30d3f6838fb409cc311508) |
| P03 | [Generación y documentación de API y PL/SQL](P03.md) | [`e1749b3`](https://github.com/pacosepulveda/github-copilot-dotnet-oracle-student-labs/tree/e1749b37dd81b7ed8b30d3f6838fb409cc311508) | [`4fa9743`](https://github.com/pacosepulveda/github-copilot-dotnet-oracle-student-labs/tree/4fa97430362b561f506a623abfda2b69a94d413f) |
| P04 | [Refactorización sin regresiones](P04.md) | [`4fa9743`](https://github.com/pacosepulveda/github-copilot-dotnet-oracle-student-labs/tree/4fa97430362b561f506a623abfda2b69a94d413f) | [`7c2e76d`](https://github.com/pacosepulveda/github-copilot-dotnet-oracle-student-labs/tree/7c2e76d941fc7bc7a10fd4e08a217f0b18a54de4) |
| P05 | [Testing, casos límite y diagnóstico](P05.md) | [`7c2e76d`](https://github.com/pacosepulveda/github-copilot-dotnet-oracle-student-labs/tree/7c2e76d941fc7bc7a10fd4e08a217f0b18a54de4) | [`4879492`](https://github.com/pacosepulveda/github-copilot-dotnet-oracle-student-labs/tree/48794921c26b71b74468acb471f6c1f0552d83f7) |
| P06 | [Desarrollo seguro](P06.md) | [`4879492`](https://github.com/pacosepulveda/github-copilot-dotnet-oracle-student-labs/tree/48794921c26b71b74468acb471f6c1f0552d83f7) | [`88a8efd`](https://github.com/pacosepulveda/github-copilot-dotnet-oracle-student-labs/tree/88a8efdd902fcbb65bdce3ec7eebb84cfc082ddf) |
| P07 | [Planificación y supervisión de agentes](P07.md) | [`88a8efd`](https://github.com/pacosepulveda/github-copilot-dotnet-oracle-student-labs/tree/88a8efdd902fcbb65bdce3ec7eebb84cfc082ddf) | [`0f71718`](https://github.com/pacosepulveda/github-copilot-dotnet-oracle-student-labs/tree/0f71718111a83b2278db270bd5722d90c22af194) |
| P08 | [Copilot CLI y automatización](P08.md) | [`0f71718`](https://github.com/pacosepulveda/github-copilot-dotnet-oracle-student-labs/tree/0f71718111a83b2278db270bd5722d90c22af194) | [`ea60006`](https://github.com/pacosepulveda/github-copilot-dotnet-oracle-student-labs/tree/ea60006d051f3519ed18318d296eaf83b9f10dbc) |
| P09 | [Personalización y extensibilidad](P09.md) | [`ea60006`](https://github.com/pacosepulveda/github-copilot-dotnet-oracle-student-labs/tree/ea60006d051f3519ed18318d296eaf83b9f10dbc) | Plantillas P09 y evidencia de ejecución |

## Repetir una práctica

1. Abre esta guía en GitHub en el navegador. Si aún no tienes entorno, sigue [la preparación de Codespaces o VS Code](../docs/setup-guide.md). Si necesitas preservar una práctica anterior o tienes datos modificados, utiliza una copia o Codespace independiente (comprueba la cuota).
2. Detén tu API manual con Ctrl+C. En el repositorio de alumnos comprueba `git remote -v`, `git branch --show-current` y `git status --short`. Conserva tus cambios en una rama con commits locales revisados o una copia autorizada, incluyendo archivos nuevos. No publiques secretos. Si no está limpio, no cambies de rama hasta preservar el trabajo. No uses `git reset --hard` ni `git clean -fdx` como rutina de repaso.
3. Ejecuta los comandos de checkpoint indicados en cada solución. Los commits son públicos; el checkout de una rama antigua elimina de la vista archivos nuevos, no de la rama donde se guardaron. La rama nueva puede mantenerse local; no es necesario hacer push.
4. Comprueba Oracle en tu entorno. Git no restaura tablas ni datos. Sigue solo las migraciones o recargas de paquete indicadas para esa práctica. No ejecutes `Insurance.DbTool init` sobre datos que quieras conservar. Para P00/P01, usa una base sintética nueva si tienes dudas sobre el seed; para las prácticas posteriores sigue las preparaciones particulares.
5. Usa Copilot Free o la licencia disponible. Si faltan completaciones, NES, Agent, CLI, Skills o MCP por cuota, versión o política, utiliza la referencia para estudiar y deja constancia de la función no ejecutada. Una respuesta textual no acredita una ejecución de herramienta. Si falla Apply in Editor, aplica manualmente los fragmentos revisados. No compartas `.env`, credenciales, tokens ni datos reales. No publiques puertos Oracle o de laboratorio.
6. Guarda los resultados y detén el Codespace cuando acabes. Eliminar un Codespace elimina su trabajo no conservado y su base local.

## Contenido adicional

- [Guía de Agent Skills](../docs/copilot-agent-skills.md)
- [P10 — Crear, usar y verificar una Skill](../labs/P10/README.md)
- [P10 — Solución paso a paso](../labs/P10/SOLUTION.md)
