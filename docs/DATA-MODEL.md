# Modelo lógico Oracle
Esquemas sugeridos: SECURITY, CORE, CPE, VALIDATION, PAYROLL, DETRACTION, TAX, DOCUMENT, INTEGRATION y AUDIT.

Entidades: FIRM, COMPANY, USER_ACCOUNT, FIRM_MEMBERSHIP, INVOICE, INVOICE_PARTY, INVOICE_LINE, DOCUMENT, INVOICE_DOCUMENT, VALIDATION_BATCH, VALIDATION_RESULT, PROCESS, INTEGRATION_RUN y AUDIT_EVENT.

Reglas: toda entidad debe estar vinculada al estudio/empresa autorizados; RUC validado y con unicidad según negocio; documentos con hash SHA-256; índices orientados a COMPANY_ID + PERIOD + STATUS. Definir DDL tras confirmar versión Oracle, volúmenes, tablespaces, cifrado y estándares DBA.
