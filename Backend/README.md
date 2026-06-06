# Backend de seguros (.NET 10)

## Requisitos previos

- SDK de .NET 10
- Docker (opcional, para `docker-compose` y pruebas de integración)

## Ejecución local

1. Iniciar dependencias:

```bash
docker compose up -d
```

2. Ejecutar la API (en Development aplica migraciones EF y siembra datos demo + reglas de precios en Mongo si faltan):

```bash
dotnet run --project src/Api/Insurance.Api
```

3. Swagger UI: `https://localhost:<puerto>/swagger`

### Usuario demo (siembra en Development)

- Email: `demo@example.com`
- Contraseña: `Password1`

## Configuración

Ver `src/Api/Insurance.Api/appsettings.json` para las secciones `ConnectionStrings:PostgreSql`, `Mongo` y `Jwt`.

## Pruebas

### Pruebas automatizadas

Ejecutar toda la solución:

```bash
dotnet test Insurance.Backend.sln
```

Solo pruebas unitarias (no requiere Docker):

```bash
dotnet test tests/UnitTests/Insurance.UnitTests
```

Solo pruebas de integración (requiere Docker en ejecución):

```bash
dotnet test tests/IntegrationTests/Insurance.IntegrationTests
```

Si Docker no está disponible, los tests marcados con `[SkippableFact]` se omiten y el resto de la solución puede seguir en verde.

Filtrar un archivo de tests concreto:

```bash
dotnet test --filter "FullyQualifiedName~CreateQuoteUseCaseTests"
```

#### Parámetros de ejemplo (unitarias)

| Archivo de test | Qué valida | Datos de ejemplo |
|----------------|------------|------------------|
| `CreateQuoteUseCaseTests` | Persistencia de cotización con `rulesVersion` | `InsuredValue=50000`, `PropertyType=House`, reglas con `BaseFactor=0.01` → prima esperada `500` |
| `PricingEngineTests` | Cálculo de prima según factores | Ajustes por provincia, tipo de propiedad y nivel de cobertura |
| `CancelPolicyUseCaseTests` | Solo el dueño puede cancelar | Usuario distinto al `UserId` de la póliza → excepción de autorización |

### Pruebas manuales (Swagger o curl)

1. `docker compose up -d`
2. `dotnet run --project src/Api/Insurance.Api`
3. Abrir `/swagger` o usar curl contra `https://localhost:<puerto>`

Los enums en JSON se envían como **texto** (`House`, `Basic`, etc.) gracias a `JsonStringEnumConverter`.

| Método | Ruta | Autenticación | Cuerpo de ejemplo |
|--------|------|---------------|-------------------|
| POST | `/api/quotes` | No | Ver JSON abajo |
| POST | `/api/auth/login` | No | `{ "email": "demo@example.com", "password": "Password1" }` |
| GET | `/api/policies` | Bearer JWT | Sin cuerpo |
| POST | `/api/policies/{policyId}/cancel` | Bearer JWT | Sin cuerpo; `policyId` del listado de pólizas |
| POST | `/api/claims` | Bearer JWT | `{ "policyId": "<guid-de-tu-poliza>", "description": "Filtración en cocina", "reportedAmount": 15000 }` |

Cotización pública (`POST /api/quotes`):

```json
{
  "insuredValue": 100000,
  "province": "Buenos Aires",
  "propertyType": "House",
  "coverageLevel": "Basic"
}
```

Valores válidos de enums: `propertyType` → `House`, `Apartment`; `coverageLevel` → `Basic`, `Premium`.

#### Ejemplo curl (login y listar pólizas)

```bash
# 1) Login y guardar token (ajustá la URL y el puerto)
curl -sk -X POST https://localhost:5001/api/auth/login \
  -H "Content-Type: application/json" \
  -d "{\"email\":\"demo@example.com\",\"password\":\"Password1\"}"

# 2) Copiar accessToken de la respuesta y usarlo:
curl -sk https://localhost:5001/api/policies \
  -H "Authorization: Bearer <accessToken>"
```

Cotización sin autenticación:

```bash
curl -sk -X POST https://localhost:5001/api/quotes \
  -H "Content-Type: application/json" \
  -d "{\"insuredValue\":100000,\"province\":\"Buenos Aires\",\"propertyType\":\"House\",\"coverageLevel\":\"Basic\"}"
```

Más contexto arquitectónico y sobre Testcontainers: [docs/architecture.md](docs/architecture.md).
