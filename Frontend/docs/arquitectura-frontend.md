# Arquitectura del frontend MVC

Este proyecto es un **cliente** de la API de seguros. Toda regla de negocio (precios, validaciones de dominio, persistencia) vive en el backend.

## Qué hace y qué no hace

| Hace | No hace |
|------|---------|
| Renderizar formularios y tablas (Razor + Bootstrap 5) | Calcular primas ni cargar reglas de MongoDB |
| Llamar a los endpoints de [swagger.json](../openapi/swagger.json) | Duplicar validadores FluentValidation del backend |
| Guardar el JWT en sesión de servidor | Exponer el JWT al navegador (JavaScript) |
| Mostrar errores HTTP de la API en español | Crear pólizas (no existe endpoint en la API) |

## Capas

```mermaid
flowchart TB
    subgraph browser [Navegador]
        RazorViews[Vistas Razor]
    end
    subgraph mvc [Insurance.Web]
        Controllers[Controllers]
        ViewModels[ViewModels]
        ApiClient[InsuranceApiClient]
        TokenStore[SessionAuthTokenStore]
        BearerHandler[BearerTokenHandler]
    end
    subgraph backend [Backend API]
        ApiEndpoints[REST JWT]
    end
    RazorViews --> Controllers
    Controllers --> ViewModels
    Controllers --> ApiClient
    ApiClient --> BearerHandler
    BearerHandler --> TokenStore
    BearerHandler --> ApiEndpoints
```

## Patrones utilizados

### Gateway (`InsuranceApiClient`)

Una sola clase conoce las rutas (`api/quotes`, `api/auth/login`, etc.) y la serialización JSON (`camelCase`, enums como string). Los controladores dependen de `IInsuranceApiClient` por inyección de dependencias.

### DelegatingHandler (`BearerTokenHandler`)

Se encadena al `HttpClient` factory. Antes de cada petición, lee el token de `ISessionAuthTokenStore` y agrega `Authorization: Bearer ...` si existe.

### Repository de sesión (`SessionAuthTokenStore`)

Abstrae `ISession` para guardar `accessToken` y `expiresAt` tras el login. Patrón útil para testear o cambiar el almacenamiento más adelante.

### ViewModel

Objetos como `CreateQuoteViewModel` solo sirven a la vista. Se mapean a contratos de API (`CreateQuoteRequest`) en el controlador, sin lógica de precios.

### Autenticación dual (didáctica)

1. **Cookie MVC** (`AuthConstants.CookieScheme`): el navegador sabe si “hay sesión de UI” (`[Authorize]` en controladores).
2. **JWT en sesión de servidor**: el `HttpClient` usa el token real para la API.

El JWT **no** se guarda en `localStorage` ni en cookies legibles por script.

### Filtro `ValidSessionTokenFilter`

En controladores protegidos (`Policies`, `Claims`): si la cookie MVC existe pero el JWT expiró, se cierra sesión y se redirige al login.

## Flujo de login

1. El usuario envía el formulario a `AccountController`.
2. `POST /api/auth/login` devuelve `accessToken` y `expiresAt`.
3. `SessionAuthTokenStore.SaveToken` persiste el JWT.
4. `SignInAsync` crea la cookie MVC con el email.
5. Las siguientes llamadas a `/api/policies` llevan Bearer automáticamente.

## Por qué no hace falta CORS

El navegador solo habla con el sitio MVC. Las llamadas a la API las hace el **servidor** (`HttpClient`), no JavaScript desde el browser. Por eso no se configura CORS en este diseño.

## Escalado (nota para aprendizaje)

`AddDistributedMemoryCache` + sesión en memoria es suficiente en local. En varias instancias del frontend haría falta sesión distribuida (Redis) o sticky sessions para que el JWT en sesión sea coherente.

## Referencia de contrato

Siempre priorizar [openapi/swagger.json](../openapi/swagger.json) frente a suposiciones. Los nombres de propiedades JSON son **camelCase**; los enums van como texto (`House`, `Basic`, `Active`).
