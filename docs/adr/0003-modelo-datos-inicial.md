# ADR 0003 — Modelo de datos inicial (MVP)

**Fecha:** 2026-08-27
**Estado:** Aceptado y verificado — migración InitialCreate generada y aplicada en Postgres (2026-08-27)

## Entidades

- **AssetCategory**: catálogo editable (tabla, no enum) sembrado con las 15 categorías de ejemplo del alcance del proyecto (Laptop, Desktop, Monitor, Tablet, Smartphone, Keyboard, Mouse, Camera, Headset, Printer, Docking Station, Network Equipment, Adapter, Cable, Other). Un administrador podrá agregar categorías nuevas desde la aplicación más adelante, sin cambios de código.
- **Location**: ubicación física u organizacional. Plana en el MVP (sin jerarquía padre/hijo); se puede extender después.
- **Employee**: datos básicos del empleado + ubicación.
- **Asset**: entidad central. Incluye `CreatedAt`/`UpdatedAt` (vía `AuditableEntity`), estado (`AssetStatus`), y referencias a categoría y ubicación.
- **AssetAssignment**: un registro por cada check-out/check-in. Nunca se actualiza para "borrar" un préstamo anterior — un nuevo check-in solo llena `ReturnedAt`/`ReturnCondition` en la misma fila, y una nueva asignación crea una fila nueva. Esto preserva el historial completo de auditoría exigido por el proyecto.
- **AssetStatusHistory**: traza cada cambio de estado del activo (Available → Assigned → InRepair → ...), independiente del historial de asignaciones.

## Decisiones clave

1. **Estados como texto en la base de datos** (`HasConversion<string>()`), no como enteros. Cuesta un poco más de espacio, pero permite leer el historial directamente con SQL (`SELECT * FROM "AssetStatusHistories" WHERE "ToStatus" = 'Retired'`) sin tener que conocer el mapeo enum↔número — alineado con el objetivo de trazabilidad del proyecto.
2. **Ningún borrado físico de Asset/Employee/Assignment.** El modelo no expone una operación de "delete" para activos con historial; el ciclo de vida se maneja cambiando `Status` a `Retired`/`Disposed`, tal como pide la especificación del proyecto. Las claves foráneas desde `AssetAssignment`/`AssetStatusHistory` hacia `Asset` usan `Restrict`/`Cascade` según corresponde para que el historial nunca quede huérfano.
3. **`TechAssetDbContext` hereda de `IdentityDbContext<ApplicationUser>`**: las tablas de ASP.NET Core Identity (usuarios, roles, claims) conviven en la misma base de datos que las tablas de negocio, en el mismo `DbContext`. Es el patrón más simple para este tamaño de proyecto; si más adelante se requiere separar Identity en su propia base de datos, es un cambio localizado.
4. **`AssignedByUserId` / `ChangedByUserId` son `string?`** (no una FK dura a `AspNetUsers`), del mismo largo que `IdentityUser.Id` (450 caracteres). Se deja como referencia débil para no acoplar el historial de negocio a la tabla de Identity todavía; se puede endurecer a FK real en una iteración posterior si se necesita.

## Siguiente paso manual (importante)

Este scaffold se generó en un entorno sin acceso a NuGet, por lo que **no fue posible ejecutar `dotnet ef migrations add`** (requiere que el proyecto compile con los paquetes de EF Core ya restaurados). Los archivos de migración (carpeta `Migrations/`) todavía no existen.

Una vez que tengas `dotnet restore` funcionando localmente (o cuando retome el puente a tu máquina), el siguiente comando genera la primera migración:

```bash
cd backend
dotnet restore
dotnet tool install --global dotnet-ef   # si no lo tienes instalado
dotnet ef migrations add InitialCreate -p src/TechAsset.Infrastructure -s src/TechAsset.Api -o Persistence/Migrations
```

Y, con el contenedor de Postgres levantado (`docker compose up -d` desde `docker/`):

```bash
dotnet ef database update -p src/TechAsset.Infrastructure -s src/TechAsset.Api
```
