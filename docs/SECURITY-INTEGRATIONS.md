# Seguridad e integraciones
OAuth2/OIDC, tokens breves, refresh rotativo, MFA sensible y RBAC con alcance por estudio/empresa. TLS, cifrado en reposo, secretos en secret manager, no guardar Clave SOL en texto plano. URLs temporales para descargas.

Auditoría: actor, estudio, empresa, acción, recurso, fecha, origen, resultado y correlation ID. No registrar tokens ni secretos.

Cada conector documenta autorización, alcance, límites, formatos, disponibilidad y errores. Confirmar canal oficial vigente antes de automatizar descargas o presentación tributaria; en ausencia de integración permitida, usar importación/exportación manual.

Resiliencia: timeout, circuit breaker, reintentos limitados, DLQ, Outbox e idempotencia. Definir RPO/RTO y probar restauraciones.
