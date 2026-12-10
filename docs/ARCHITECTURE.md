# Arquitectura
Monolito modular inicial en ASP.NET Core con módulos de dominio aislados. Oracle conserva datos transaccionales y metadatos; object storage conserva XML/CDR/PDF; RabbitMQ distribuye trabajos; workers .NET procesan importaciones, validaciones y reportes.

```mermaid
flowchart TB
 WEB[React Web] --> API[ASP.NET Core API]
 MOB[.NET MAUI] --> API
 API --> MOD[Modulos de dominio]
 MOD --> ORA[(Oracle)]
 MOD --> OBJ[(Object Storage)]
 API --> MQ[RabbitMQ]
 MQ --> WRK[.NET Workers]
 WRK --> EXT[Fuentes autorizadas]
```

Patrones: Outbox, idempotencia, correlation ID, reintentos con backoff, DLQ, timeout y circuit breaker. Candidatos futuros a extracción: procesamiento CPE, motor de validación y reportes. No introducir Kubernetes en la primera etapa sin justificación operativa.
