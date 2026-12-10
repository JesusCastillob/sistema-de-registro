# API REST inicial
Base path `/api/v1`, JSON UTF-8, OAuth2/OIDC.

| Método | Ruta | Propósito |
|---|---|---|
| GET/POST | /firms | Estudios |
| GET/POST | /companies | Empresas |
| GET | /invoices | Consulta de comprobantes |
| POST | /invoices/imports | Crear importación |
| POST | /validations/batches | Crear lote de validación |
| GET | /validations/batches/{id} | Resultado de lote |
| GET | /documents/{id}/download | Descarga autorizada |
| GET | /receipts | Recibos registrados/importados |
| GET | /detractions | Constancias registradas |
| GET | /declarations | Artefactos tributarios |
| GET | /processes/{id} | Estado de proceso |
| GET | /reports/summary | Resumen |

Importaciones y validaciones responden `202 Accepted` con `processId`. Estados: queued, running, completed, completed_with_warnings, failed, cancelled. Aplicar paginación, autorización por tenant, idempotencia y trazabilidad. Los endpoints no implican integración SUNAT activa.
