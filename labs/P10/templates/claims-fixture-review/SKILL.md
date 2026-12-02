---
name: claims-fixture-review
description: Revisa el fixture sintético de siniestros data/examples/claims-demo.json de Insurance Claims Platform; úsala cuando se solicite validar el contrato JSON, evidencias de calidad o el informe de revisión del fixture P08.
---

# Revisar fixture sintético de siniestros

## Alcance

Solo el fixture `data/examples/claims-demo.json` y los recursos de esta Skill. No leer secretos, `.env`, datos reales ni configuración personal. No escribir archivos, acceder a red, consultar Oracle, ejecutar SQL o modificar pruebas. No hacer commit/push. No ampliar permisos.

## Procedimiento

1. Lee [references/checklist.md](references/checklist.md) para conocer el contrato y separar comprobaciones automáticas y manuales.
2. Revisa [scripts/review-fixture.mjs](scripts/review-fixture.mjs). Desde la raíz del workspace, solicita aprobación manual para ejecutar exactamente:

   ```bash
   node .github/skills/claims-fixture-review/scripts/review-fixture.mjs
   ```

   Solo si el usuario pide explícitamente una demostración negativa, solicita aprobación para el mismo comando con `--negative-demo`. No uses otros argumentos. El modo negativo modifica una copia en memoria, no el archivo.
3. Usa el código de salida y la salida real. Si no ejecutaste el script, informa «NO VERIFICADO». Si devuelve código no cero, informa «FAIL» y la regla indicada; no repitas automáticamente ni cambies el fixture o el validador para aprobar.
4. Realiza una revisión estática de privacidad del fixture ficticio, sin reproducir descripciones ni datos personales en el informe. Si parece contener datos reales o secretos, detente y avisa sin exponerlos. No declares ausencia garantizada de PII ni secretos.
5. Devuelve el informe siguiente sin editar archivos.

## Formato

- Skill utilizada: nombre y recursos efectivamente consultados (o no verificado).
- Modo: normal o negativo controlado.
- Validación automática: PASS / FAIL / NO VERIFICADO; código de salida observado y regla relevante.
- Privacidad: revisión humana pendiente; observaciones estáticas sin valores sensibles.
- Decisión: aceptar fixture para revisión humana / rechazar por incumplimiento / no verificable.
- Límites: solo fixture sintético; no prueba Oracle, API ni seguridad global.

No afirmes que una herramienta se ejecutó si no hay evidencia de ejecución. No marques el modo negativo como éxito de validación del fixture alterado: el rechazo esperado demuestra que el control detecta un error.
