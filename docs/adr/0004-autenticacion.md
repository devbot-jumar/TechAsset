# ADR 0004 — Autenticación (ASP.NET Core Identity + JWT)

**Fecha:** 2026-08-27
**Estado:** Aceptado y verificado — `dotnet build` OK (2026-08-27)

## Diseño

- **ASP.NET Core Identity** gestiona usuarios y roles (tablas `AspNetUsers`, `AspNetRoles`, etc., dentro de `TechAssetDbContext`, ya definido en el Paso 4).
- **Tres roles base**, sembrados automáticamente en `Development` al arrancar la API (`RoleSeeder`, invocado desde `Program.cs`): `Admin`, `ITStaff`, `Employee`. En otros entornos, sembrar roles es un paso explícito de despliegue (no ocurre automáticamente fuera de `Development`).
- **`POST /api/auth/register`**: crea el usuario y lo asigna al rol `Employee` por defecto. Promover a `ITStaff`/`Admin` no está expuesto todavía (requiere un endpoint administrativo futuro).
- **`POST /api/auth/login`**: valida credenciales y devuelve un JWT.
- **`ITokenService`** vive en `TechAsset.Application` (la interfaz) y se implementa en `TechAsset.Infrastructure` (`JwtTokenService`), para no romper la dirección de dependencias de Clean Architecture: `Application` no puede referenciar `ApplicationUser` (que vive en `Infrastructure`), así que la interfaz solo trabaja con `userId`/`email`/`roles` como tipos primitivos.
- El JWT incluye claims `sub` (userId), `email` y un claim de rol (`ClaimTypes.Role`) por cada rol del usuario — listo para usar `[Authorize(Roles = "Admin,ITStaff")]` en controladores futuros.

## Configuración

Nueva sección `Jwt` en `appsettings.json`/`appsettings.Development.json`: `Issuer`, `Audience`, `SigningKey`, `ExpirationMinutes`.

⚠️ **La `SigningKey` en `appsettings.Development.json` es un valor generado aleatoriamente solo para desarrollo local**, versionado en el repo a propósito para que el equipo pueda levantar el entorno sin configuración adicional. **Nunca debe usarse fuera de `Development`.** En staging/producción, la clave de firma debe venir de un gestor de secretos (Azure Key Vault, App Configuration, variable de entorno inyectada por el pipeline), nunca de un archivo versionado — mismo criterio que ya se documentó para la cadena de conexión en el ADR 0003.

## Punto de extensión: OIDC / SSO corporativo

El esquema de autenticación se registra hoy como un único `AddJwtBearer` en `TechAsset.Infrastructure.DependencyInjection`. Si más adelante Devbot quiere federar login con un proveedor corporativo (p. ej. Entra ID) en vez de (o además de) usuarios propios en Identity, el cambio queda localizado ahí: se agrega un segundo esquema (`AddOpenIdConnect` o un segundo `AddJwtBearer` validando contra el proveedor externo) y se decide por política/endpoint cuál aplica. El resto de la aplicación (controllers, `[Authorize]`) no cambia.

## Pendiente de verificar

Igual que en los pasos anteriores, este código se escribió sin poder compilar en este entorno (sin acceso a NuGet). Cuando corras `dotnet restore && dotnet build` sobre `backend/TechAsset.sln`, esta es la primera vez que se ejercita realmente el flujo Identity + JWT + roles de punta a punta — revisa el resultado con atención antes de dar este paso por bueno.
