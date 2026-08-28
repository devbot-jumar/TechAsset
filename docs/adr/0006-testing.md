# ADR 0006 — Testing (backend, frontend, E2E)

**Fecha:** 2026-08-27
**Estado:** Aceptado y verificado — `dotnet test`: 7/7 OK (2026-08-27)

## Backend

- **TechAsset.Domain.Tests** (xUnit + FluentAssertions): pruebas puras de entidades, sin dependencias externas. Ejemplos: `EmployeeTests` (cálculo de `FullName`), `AssetAssignmentTests` (`IsActive`).
- **TechAsset.Application.Tests** (xUnit + FluentAssertions + Moq): por ahora Application solo tiene `ITokenService`, así que se dejó un ejemplo (`TokenServiceUsageExampleTests`) que muestra el patrón de mockear interfaces de Application con Moq — referencia para cuando se agreguen casos de uso reales.
- **TechAsset.Api.IntegrationTests** (xUnit + FluentAssertions + `Microsoft.AspNetCore.Mvc.Testing` + `Testcontainers.PostgreSql`): `TechAssetWebApplicationFactory` levanta un contenedor real de Postgres (imagen `postgres:18-alpine`, igual que en desarrollo) por corrida de pruebas, aplica las migraciones, y fuerza el entorno `Development` para que se siembren los roles base. `AuthEndpointsTests` prueba el flujo completo `POST /api/auth/register` → `POST /api/auth/login` contra ese Postgres real — no contra un proveedor in-memory — para que las pruebas atrapen problemas reales de constraints/FKs, no solo de lógica en memoria.
- Se agregó `public partial class Program { }` al final de `Program.cs`: es un requisito conocido de ASP.NET Core para que `WebApplicationFactory<Program>` pueda referenciar la clase `Program` generada por los top-level statements (por defecto es `internal`).

**Requisito para correr `TechAsset.Api.IntegrationTests`:** Docker Desktop corriendo (Testcontainers lo necesita para levantar el Postgres de prueba). Los runners de Azure Pipelines hospedados por Microsoft ya traen Docker, así que esto no debería ser un problema en CI (Paso 8).

## Frontend

Vitest + React Testing Library, configurados en `vite.config.ts` (bloque `test`, entorno `jsdom`). `src/test/setup.ts` importa los matchers de `@testing-library/jest-dom`. Ejemplo: `src/pages/LoginPage.test.tsx` verifica que el formulario de login renderiza sus campos y botón — smoke test de que MUI + el componente están bien cableados, no una prueba de lógica de negocio (todavía no hay).

## E2E

Carpeta `e2e/` en la raíz del repo (separada de `frontend/`, ya que en el stack acordado E2E es su propia capa). Playwright con `webServer` configurado para levantar automáticamente `npm run dev` del frontend antes de correr las pruebas. El único test de ejemplo (`login.spec.ts`) es un smoke test visual — abre `/login` y verifica que los campos están visibles. No hace login real todavía (para eso necesitaría el backend + Postgres corriendo también); se puede ampliar cuando haya flujos de negocio reales que probar de punta a punta.

## Cómo correr todo (pendiente de que lo verifiques)

Backend (con Docker Desktop corriendo):
```powershell
cd backend
dotnet test
```

Frontend:
```powershell
cd frontend
npm install
npm test
```

E2E (instala también los navegadores de Playwright, descarga pesada — hazlo en tu máquina, no en CI todavía):
```powershell
cd e2e
npm install
npx playwright install
npm test
```

## Corrección: orden de migración vs. siembra de roles

Primer intento de `dotnet test` falló: `RoleSeeder` corría antes de que existieran las tablas de Identity, porque `Program.cs` solo sembraba roles pero nunca migraba la base automáticamente (se asumía que el desarrollador ya había corrido `dotnet ef database update` a mano). En modo `Development` — que es el que `TechAssetWebApplicationFactory` fuerza para las pruebas — ahora `Program.cs` aplica `dbContext.Database.MigrateAsync()` antes de `RoleSeeder.SeedAsync(...)`. Esto además significa que, en desarrollo local normal, la base se mantiene al día automáticamente al arrancar la API (ya no hace falta correr `dotnet ef database update` manualmente cada vez que hay una migración nueva) — en otros entornos, migrar sigue siendo un paso explícito de despliegue, no automático.

**Verificación:** `dotnet test` (backend) 7/7 OK; `npm test` (frontend, Vitest) 1/1 OK; `npm test` (e2e, Playwright) 1/1 OK — todos el 2026-08-27.
