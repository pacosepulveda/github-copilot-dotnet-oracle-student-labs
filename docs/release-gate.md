# Checklist de entrega — objetivo del final del curso

**Estado:** objetivo didáctico, no evidencia de que esté implementado. Se aplica sobre una versión final de referencia después de P09. No desplegar esta aplicación en un entorno productivo real del cliente.

| Control | Evidencia exigida | Resultado al iniciar P00 |
|---|---|---|
| Código y contrato API | HTTP válido/negativo y OpenAPI de la versión entregada | Pendiente de ampliar |
| Oracle/PLSQL | Esquema reproducible, package compilado y transacciones comprobadas | Función básica inicial |
| Validación de cambios | Compilación Release, tests unitarios/integración y smoke | Pruebas básicas; piloto pendiente |
| Seguridad | Pruebas de acceso por recurso, parametrización y revisión de secretos | Pendiente de ejercicios de seguridad |
| Análisis | Static analysis y dependencias, limitaciones documentadas | Pendiente |
| Operación | Health live/ready, logs/correlation ID, configuración externa | Health simple inicial |
| CI | Resultados de trabajo GitHub Actions asociados a commit | Pendiente |
| Paquete entregable | Publicación .NET o imagen OCI de runtime, smoke de integración aislada | Pendiente |
| Documentación | Requisitos, arranque, rollback básico y riesgos de producción | Documentación inicial |

**Decisión final:** GO o NO-GO para revisión de despliegue en *integración de laboratorio*. GO no equivale a «cumple todos los requisitos de producción de la empresa».

El instructor proporcionará el pipeline y la estrategia de publicación como parte de la infraestructura. Los alumnos desarrollarán funcionalidades con Copilot, revisarán cambios y aportarán evidencias; no tienen que configurar la plataforma corporativa desde cero.
