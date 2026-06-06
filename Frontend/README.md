# Frontend de seguros (ASP.NET Core MVC)

Cliente web **solo presentación** que consume la API del backend definida en [openapi/swagger.json](openapi/swagger.json). No incluye lógica de negocio, precios, EF Core ni MongoDB.

## Requisitos previos

- SDK de .NET 10
- Backend en ejecución (ver [Backend/README.md](../Backend/README.md))
- Docker (opcional, para PostgreSQL y MongoDB del backend)

## Ejecución local

1. Levantar dependencias y API del backend:

```bash
cd ../Backend
docker compose up -d
dotnet run --project src/Api/Insurance.Api
```

2. Verificar que `Api:BaseUrl` en [appsettings.Development.json](src/Insurance.Web/appsettings.Development.json) coincida con el puerto HTTPS del backend (por defecto `https://localhost:7264/`).

3. Ejecutar el frontend:

```bash
cd Frontend
dotnet run --project src/Insurance.Web
```

4. Abrir la URL que muestra la consola (por ejemplo `https://localhost:7038`).

Si el navegador no confía en el certificado de desarrollo:

```bash
dotnet dev-certs https --trust
```

## Arquitectura resumida

| Capa | Ubicación | Rol |
|------|-----------|-----|
| Vistas Razor | `Views/` | HTML y formularios (español en UI) |
| ViewModels | `Models/ViewModels/` | Datos de formularios; sin reglas de precios |
| Controladores | `Controllers/` | Orquestan llamadas a la API |
| Cliente HTTP | `Services/Api/` | `HttpClient` manual según OpenAPI |
| Contratos | `Services/Api/Contracts/` | DTOs 1:1 con swagger.json |
| Sesión + JWT | `Infrastructure/Session/` | Token en servidor; cookie MVC solo para UI |

Detalle: [docs/arquitectura-frontend.md](docs/arquitectura-frontend.md).

## Pruebas manuales (con parámetros de ejemplo)

Asegurate de tener el backend en **Development** (siembra usuario demo y pólizas).

### 1. Cotización pública (sin login)

1. Ir a **Cotizar**.
2. Completar:

| Campo | Valor de ejemplo |
|-------|------------------|
| Valor asegurado | `100000` |
| Provincia | `Buenos Aires` |
| Tipo de propiedad | `House` |
| Nivel de cobertura | `Basic` |

3. Enviar. Deberías ver **Id de cotización**, **Prima** y **Versión de reglas** devueltos por la API.

### 2. Iniciar sesión

1. Ir a **Iniciar sesión**.
2. Usar el usuario demo del backend:

| Campo | Valor |
|-------|--------|
| Correo | `demo@example.com` |
| Contraseña | `Password1` |

3. Tras el login, la navegación muestra **Mis pólizas** y **Nuevo siniestro**.

### 3. Listar y cancelar pólizas

1. Ir a **Mis pólizas**.
2. Verificar que aparecen pólizas del usuario demo (siembra del backend).
3. En una póliza **Active**, pulsar **Cancelar** y confirmar.
4. El estado debería pasar a `Cancelled` al recargar.

### 4. Registrar un siniestro

1. Ir a **Nuevo siniestro**.
2. Elegir una póliza **activa** del desplegable (el `policyId` viene del listado de la API).
3. Ejemplo:

| Campo | Valor de ejemplo |
|-------|------------------|
| Descripción | `Filtración en cocina` |
| Monto reportado | `15000` |

4. Enviar. Deberías ver mensaje de éxito con el `claimId` devuelto por la API.

### Errores frecuentes

| Síntoma | Causa probable |
|---------|----------------|
| Error de conexión al cotizar/login | Backend apagado o `Api:BaseUrl` incorrecto |
| Lista de pólizas vacía | Backend sin siembra; no estás en Development |
| 401 al listar pólizas | Sesión expirada; volver a iniciar sesión |
| Desplegable de siniestros vacío | No hay pólizas activas |

## Contrato OpenAPI

El archivo [openapi/swagger.json](openapi/swagger.json) es la referencia de rutas y esquemas. Los DTOs en `Services/Api/Contracts/` deben mantenerse alineados si la API cambia.

## Solución

```bash
dotnet build Insurance.Frontend.slnx
```
