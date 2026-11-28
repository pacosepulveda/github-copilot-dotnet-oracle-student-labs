# Estándares de trabajo del equipo — Insurance Claims Platform

**Guía de ingeniería para una aplicación de entrenamiento**. Estas reglas describen qué se espera de una contribución profesional, no afirman que el baseline P00 las implemente todas. El objetivo del curso sigue siendo aprender a usar Copilot, no construir una infraestructura empresarial desde cero.

## Principios
1. **Cambios pequeños y revisables**: entender el requisito, identificar archivos, formular criterios de aceptación, pedir ayuda a Copilot, revisar diff, probar y explicar la solución. No aceptar un cambio solo porque «el agente dice que funciona».
2. **API REST consistente**: no romper rutas existentes; DTO para contratos, validación de entrada, errores normalizados con Problem Details cuando se introduzcan, OpenAPI actualizado, y códigos HTTP de éxito/error comprobados.
3. **Reglas de negocio explícitas**: la vigencia de póliza, importes y estados se prueban en casos normales y límites. Evitar lógica de negocio escondida en `Program.cs`.
4. **Oracle real y seguro**: parametrizar valores en ODP.NET, verificar los paquetes PL/SQL con Oracle, respetar constraints y transacciones, evitar SQL dinámico inseguro y no utilizar SYSTEM en la API.
5. **Calidad**: tests unitarios e integración según alcance, casos negativos, revisión de logs y cambios localizados. Si una prueba falla, diagnosticar; nunca cambiar el esperado simplemente para que pase.
6. **Seguridad y privacidad**: solo datos ficticios; ningún secreto o token en Git, prompts o logs. Sin acceso a datos reales de clientes. Identidades ficticias de clase no son SSO corporativo. No abrir Oracle al exterior.
7. **Operación/entrega**: configuración por entorno, artefacto de publicación reproducible, health checks, logs/correlación, resultados de CI y procedimiento básico de diagnóstico/rollback cuando estén implementados.
8. **Políticas de IA**: usar únicamente funciones autorizadas para la cuenta, revisar comandos antes de permitir que Copilot CLI o Agent los ejecute; evitar enviar código corporativo no autorizado.

## Definition of Done para un cambio de laboratorio

- [ ] El requisito y los casos válidos/negativos están comprendidos.
- [ ] Las propuestas de Copilot han sido revisadas y no introducen cambios fuera de alcance.
- [ ] Compilación y pruebas pertinentes ejecutadas (no solo sugeridas).
- [ ] SQL/PLSQL verificado en Oracle cuando el cambio lo exige.
- [ ] Contrato API y documentación actualizados cuando proceda.
- [ ] No se han versionado secretos ni datos personales.
- [ ] Diff de Git comprensible; explicar una decisión y un riesgo residual.
- [ ] La funcionalidad es reproducible desde el checkpoint indicado.

## Resultado final de formación
Un proyecto con el que practicar el proceso de entrega a un **entorno de integración de laboratorio**: build, test, seguridad, paquete/imagen y comprobación del servicio. No implica autorización para desplegar en producción corporativa. La organización receptora debe validar identidad, secretos, infraestructura, seguridad, rendimiento, políticas y aprobación de cambios.

## Estado actual
P00 es un **baseline de aprendizaje en piloto**. Los requisitos de entrega finales, la CI, los controles adicionales y las funcionalidades de P01–P09 se incorporarán gradualmente; no los marques como cumplidos hasta ejecutarlos.
