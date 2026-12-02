# Contrato de revisión del fixture P08

## Automático

- JSON válido, array de exactamente tres objetos.
- Campos exactos: id, policyId, incidentDate, reportedAt, amount, status, description.
- IDs reservados únicos: 980801, 980802, 980803.
- Pólizas activas 101, 102 y 104; la fecha del incidente debe estar en 2026 y no exceder 30/06 para póliza 102 ni 31/12 para las otras.
- Fechas reales ISO YYYY-MM-DD. La comunicación no precede al incidente.
- Importe numérico positivo de hasta dos decimales y representable en céntimos seguros.
- Estado OPEN, IN_REVIEW, APPROVED o REJECTED.
- Descripción de texto no blanca, máximo 200 caracteres Unicode.

## Manual

- Datos inequívocamente ficticios y adecuados para el objetivo de prueba.
- No contiene datos personales, credenciales, tokens ni contenido confidencial.
- Pertinencia y diversidad de casos; no extrapolar la cobertura a otros datos.

El script no consulta Oracle. Los límites de póliza son parte del contrato sintético P08, no una fuente dinámica de pólizas. Un PASS no prueba ausencia de información sensible ni autoriza insertar datos.
