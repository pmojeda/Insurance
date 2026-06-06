# Backend de seguros — Arquitectura

## Clean Architecture (estricta)

Esta solución sigue **Clean Architecture** con **un caso de uso por carpeta** en la capa Application (sin Vertical Slice ni “application services” monolíticos).

| Capa | Responsabilidad |
|--------|------------------|
| **Api** | HTTP, cableado de autenticación, Swagger, middleware. **Sin reglas de negocio.** Delega en casos de uso de Application. |
| **Application** | Casos de uso (orquestación), DTOs (`Input`/`Output`), validadores (FluentValidation) e **interfaces** hacia infraestructura. |
| **Domain** | Entidades, value objects y lógica de dominio **pura** (p. ej. `PricingEngine`). **Sin EF, Mongo ni ASP.NET.** |
| **Infrastructure** | EF Core (PostgreSQL), MongoDB, implementaciones de repositorios, Identity + JWT. |

Regla de dependencias: **Domain** no depende de nadie. **Application** solo depende de **Domain**. **Infrastructure** implementa interfaces de Application. **Api** compone todo vía inyección de dependencias (DI).

## Por qué PostgreSQL + MongoDB

- **PostgreSQL (EF Core)** almacena datos **relacionales y transaccionales** con consistencia fuerte: **usuarios (Identity)**, **pólizas** y **siniestros**. Tienen relaciones claras y encajan en un modelo relacional.
- **MongoDB** se usa **solo** para:
  1. **Reglas de precios** — documentos versionados, editables sin redeploy; se cargan al cotizar.
  2. **Historial de cotizaciones** — auditoría/historial append-friendly (incluye `rulesVersion`).

**No hay otras colecciones MongoDB** por diseño (límites operativos claros).

## Estructura de casos de uso (Application)

Cada endpoint corresponde a **una clase de caso de uso** en su carpeta:

- `UseCases/Quotes/CreateQuote/*`
- `UseCases/Users/Login/*`
- `UseCases/Policies/GetUserPolicies/*`
- `UseCases/Policies/CancelPolicy/*`
- `UseCases/Claims/CreateClaim/*`

Cada carpeta contiene:

- `*Input.cs`, `*Output.cs`
- `*UseCase.cs`
- `*Validator.cs` (FluentValidation)

## Flujo de autenticación JWT

1. El cliente llama `POST /api/auth/login` con email y contraseña.
2. `LoginUseCase` usa `IUserRepository` (respaldado por **ASP.NET Core Identity** + `UserManager`) para validar credenciales.
3. `IJwtService` emite un JWT con **`sub` (id de usuario)** y **`email`**, más **`jti`**.
4. Los endpoints protegidos usan `[Authorize]` y leen el id de usuario desde claims (`sub` / `NameIdentifier`).

## Estrategia de reglas de precios (impulsada por MongoDB)

**Los precios no deben estar hardcodeados** en C# más allá de mecánicas genéricas (p. ej. “multiplicar factores”, “multiplicador 1 si no hay fila de regla”).

1. `CreateQuoteUseCase` carga el documento de reglas activo vía `IPricingRulesRepository` (**MongoDB**).
2. El `PricingEngine` de dominio calcula la prima a partir de `QuoteData + PricingRules`.
3. La instantánea de cotización se persiste vía `IQuoteRepository` (**MongoDB**), incluyendo **`rulesVersion`** para trazabilidad.
4. Las reglas soportan versionado básico con `version` + `isActive`.

### Siembra en Development

Solo en **Development**, un hosted service (`DevelopmentDataSeeder`) aplica migraciones EF e inserta un documento inicial de reglas activas si no existe. Así el entorno local es productivo sin embeber reglas de producto en código compilado para otros entornos.

> **Producción**: cargar/actualizar reglas de precios con tu proceso operativo (herramienta admin, pipeline, etc.). La API espera al menos un documento de reglas **activo** en MongoDB.

## Nota de dominio: `InsuredProperty`

La vivienda asegurada se modela como `InsuredProperty` (no `Property`) para evitar ambigüedad con las APIs de configuración de EF Core (`Property(...)`), que generarían mapeos owned-type confusos.

## Pruebas

Detalle de comandos, JSON de ejemplo y curl: ver [README.md](../README.md#pruebas).

### Por qué esta estrategia de tests

| Tipo | Tecnología | Qué aprendés al leerlos |
|------|------------|-------------------------|
| **Unitarias** | xUnit + Moq + FluentAssertions | Probar lógica de dominio y casos de uso **sin base de datos real**: se simulan `IPricingRulesRepository`, `IPolicyRepository`, etc. |
| **Integración** | `WebApplicationFactory` + **Testcontainers** (Postgres 16 + Mongo 7) | Probar la API **como un cliente HTTP** contra el host real, con bases reales en contenedores efímeros. |

Las integración validan, por ejemplo: cotización pública con reglas de Mongo, endpoints protegidos sin token (401), y flujo login → listado de pólizas del usuario demo.

Si Docker no está en ejecución, los `[SkippableFact]` se omiten: en CI o máquinas sin Docker, `dotnet test` puede seguir en verde ejecutando solo unitarias (omitidas las de integración).

## Migraciones EF Core

Crear/actualizar migraciones desde la raíz del backend:

```bash
dotnet ef migrations add <Name> ^
  --project src/Infrastructure/Insurance.Infrastructure ^
  --startup-project src/Api/Insurance.Api ^
  --output-dir Persistence/PostgreSql/Migrations
```

Aplicar (ejemplo):

```bash
dotnet ef database update --project src/Infrastructure/Insurance.Infrastructure --startup-project src/Api/Insurance.Api
```

> **Nota:** Si volvés a generar migraciones con `dotnet ef migrations add`, EF puede sobrescribir partes de los archivos generados. Los comentarios explicativos en español al inicio de cada archivo de migración deben reaplicarse manualmente si hace falta.
