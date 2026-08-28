# TechAsset

Sistema centralizado de gestión de activos de TI (IT Asset Management System): registro, asignación, seguimiento y ciclo de vida completo de equipos y accesorios tecnológicos.

## Stack

| Capa | Tecnología |
|---|---|
| Frontend | React 19 + TypeScript |
| Build | Vite |
| UI | MUI |
| Backend | ASP.NET Core / .NET 10 LTS |
| API | REST |
| ORM | Entity Framework Core |
| Base de datos | PostgreSQL |
| DB local | Docker + Docker Compose |
| Auth | ASP.NET Core Identity + JWT/OIDC |
| Tests frontend | Vitest + React Testing Library |
| Tests backend | xUnit + FluentAssertions |
| Integration tests | WebApplicationFactory + Testcontainers |
| E2E | Playwright |
| Repositorio | Azure DevOps Repos |
| CI/CD | Azure Pipelines |
| Contenedores | Docker |

## Estructura del repositorio

```
TechAsset/
├── backend/                # Solución .NET (Clean Architecture)
│   ├── src/
│   │   ├── TechAsset.Domain/          # Entidades, enums, reglas de negocio puras
│   │   ├── TechAsset.Application/     # Casos de uso, DTOs, interfaces
│   │   ├── TechAsset.Infrastructure/  # EF Core, Identity, repositorios
│   │   └── TechAsset.Api/             # Controllers, Program.cs, configuración
│   └── tests/
│       ├── TechAsset.Domain.Tests/
│       ├── TechAsset.Application.Tests/
│       └── TechAsset.Api.IntegrationTests/
├── frontend/                # App Vite + React 19 + TypeScript + MUI
├── docker/                  # docker-compose.yml para desarrollo local (Postgres)
└── docs/
    └── adr/                 # Decisiones de arquitectura (Architecture Decision Records)
```

## Estado del proyecto

En construcción — ver `docs/adr/0001-decisiones-iniciales.md` para las decisiones de arranque.
