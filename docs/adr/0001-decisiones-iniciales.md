# ADR 0001 — Decisiones iniciales del proyecto

**Fecha:** 2026-08-27
**Estado:** Aceptado

## Contexto

Se valida el stack tecnológico propuesto para TechAsset (sistema de gestión de activos de TI) y se definen las primeras decisiones estructurales antes de generar el código base.

## Decisiones

1. **Repositorio: monorepo.** Backend y frontend viven en el mismo repositorio (`/backend`, `/frontend`), con un único pipeline de Azure Pipelines dividido en stages. Simplifica la coordinación de cambios cross-stack en un proyecto de este tamaño.

2. **Arquitectura del backend: Clean Architecture.** Cuatro proyectos (`Domain`, `Application`, `Infrastructure`, `Api`) para separar reglas de negocio de detalles técnicos (EF Core, Identity, JWT). Facilita testing unitario aislado y escalabilidad a medida que crecen los módulos (mantenimiento, reportes, etc.).

3. **Alcance del modelo de datos inicial (MVP): núcleo mínimo.** Primera migración de EF Core cubre `Asset`, `AssetCategory`, `Employee`, `Location`, `Assignment` y las tablas de historial de estado/asignación necesarias para trazabilidad. Mantenimiento, reportes y otros módulos del alcance completo se agregan en iteraciones posteriores.

4. **Pruebas de integración con Testcontainers.** En vez de un proveedor EF Core in-memory, las pruebas de integración (`WebApplicationFactory`) levantan un contenedor real de PostgreSQL vía Testcontainers, para validar restricciones reales (unique constraints, foreign keys) — alineado con el objetivo de integridad de datos del proyecto.

## Consideraciones abiertas (para decidir más adelante)

- Licencia de MUI X (Community vs Pro) si se requieren funciones avanzadas de grid (agrupación, agregaciones, export a Excel).
- Destino de despliegue en producción (Azure App Service, AKS, Container Apps) — afecta el diseño de los Dockerfiles y el pipeline de CI/CD.
- Integración futura con proveedor OIDC corporativo (p. ej. Entra ID) sobre la base de ASP.NET Core Identity + JWT.
