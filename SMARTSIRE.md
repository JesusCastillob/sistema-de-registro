# SmartSire

Plataforma de gestión contable orientada a estudios contables y contadores independientes en Perú. Su objetivo es centralizar la gestión de comprobantes electrónicos, validaciones tributarias, recibos por honorarios, detracciones y declaraciones.

## Objetivo

Facilitar la gestión de información contable y tributaria mediante una plataforma segura, trazable, escalable y multiempresa.

## Stack tecnológico

| Componente | Tecnología |
|---|---|
| Backend | C# / ASP.NET Core .NET 8 |
| Frontend web | React + TypeScript |
| Aplicación móvil | .NET MAUI + MVVM |
| Base de datos | Oracle |
| Acceso a datos | ODP.NET / Entity Framework Core cuando corresponda |
| Procesamiento asíncrono | RabbitMQ |
| Workers | .NET Worker Services |
| Documentos | Object Storage |
| Observabilidad | OpenTelemetry |

## Arquitectura

Se adopta inicialmente una arquitectura de monolito modular con separación de dominios y responsabilidades.

Los procesos de larga duración, como descarga de comprobantes, importación, validación y generación de reportes, se ejecutarán mediante workers y mensajería asíncrona.

La extracción progresiva de servicios independientes se evaluará según necesidades reales de escalabilidad, disponibilidad y autonomía de despliegue.

## Módulos funcionales

- Identidad y control de acceso.
- Estudios contables y empresas.
- Comprobantes de pago electrónicos (CPE).
- Validaciones contables y tributarias.
- Recibos por honorarios y PLAME.
- Detracciones.
- PDT y declaraciones.
- Gestión documental.
- Integraciones externas.
- Reportes y auditoría.

## Consideraciones de integración

- Validar previamente los mecanismos oficiales y autorizados de integración con SUNAT.
- No asumir la existencia de una API pública universal para descargar XML, CDR o PDF.
- Diferenciar la preparación de información tributaria de su presentación efectiva.
- No almacenar credenciales SOL en texto plano.
- Definir formalmente el alcance, las reglas y los criterios del requisito SSCO antes de implementarlo.
- Aplicar aislamiento de datos por estudio y empresa en el backend.

## Seguridad

- Autenticación basada en OAuth 2.0 / OpenID Connect.
- JWT y renovación controlada de tokens.
- MFA para perfiles y operaciones sensibles.
- TLS para comunicaciones.
- Gestión segura de secretos.
- Auditoría de operaciones relevantes.
- Control de permisos en el servidor.

## Estado del proyecto

La base inicial contempla documentación de arquitectura, diseño funcional, modelo de datos, contratos API, hoja de ruta y un scaffold inicial de ASP.NET Core.

*Importante:* esta base no representa todavía una aplicación productiva ni incluye la implementación funcional completa de los módulos, conexión operativa a Oracle, interfaz React o aplicación móvil MAUI.

## Documentación

- [Solución SmartSire](docs/SMARTSIRE-SOLUTION.md)
- [Arquitectura](docs/ARCHITECTURE.md)
- [API](docs/API.md)
- [Modelo de datos](docs/DATA-MODEL.md)
- [Hoja de ruta](docs/ROADMAP.md)
- [Seguridad e integraciones](docs/SECURITY-INTEGRATIONS.md)
- [Estructura del proyecto](docs/PROJECT-STRUCTURE.md)
-
