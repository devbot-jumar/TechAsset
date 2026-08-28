# ADR 0002 — Paquetes NuGet del backend y notas de restauración

**Fecha:** 2026-08-27
**Estado:** Aceptado y verificado — `dotnet restore` + `dotnet build` OK en Windows con .NET SDK 10 (2026-08-27)

## Contexto

La solución se generó en un entorno de nube sin acceso saliente a `api.nuget.org` (bloqueado por el proxy de red del sandbox), por lo que no fue posible ejecutar `dotnet restore` ni `dotnet add package` para resolver automáticamente las últimas versiones estables. Los archivos `.csproj` sí se generaron correctamente (la generación de plantillas no requiere red); solo la resolución de versiones de paquete quedó pendiente.

## Decisión

Para los paquetes agregados manualmente (no los que ya traía la plantilla de `dotnet new`), se usaron **versiones flotantes** de NuGet (`10.0.*`, `7.*`, `4.*`) en lugar de números de versión exactos inventados. Esto hace que el **primer `dotnet restore` que corras en tu máquina** resuelva automáticamente la última versión estable disponible dentro de esa franja.

Paquetes agregados y su ubicación:

- `TechAsset.Infrastructure`: `Microsoft.EntityFrameworkCore`, `Microsoft.EntityFrameworkCore.Design`, `Npgsql.EntityFrameworkCore.PostgreSQL`, `Microsoft.AspNetCore.Identity.EntityFrameworkCore` — todos `10.0.*`.
- `TechAsset.Api`: `Microsoft.AspNetCore.Authentication.JwtBearer`, `Microsoft.EntityFrameworkCore.Design` — `10.0.*`. (`Microsoft.AspNetCore.OpenApi` ya venía de la plantilla, fijado en `10.0.11`.)
- `TechAsset.Domain.Tests`, `TechAsset.Application.Tests`, `TechAsset.Api.IntegrationTests`: `FluentAssertions` `7.*`.
- `TechAsset.Application.Tests`: `Moq` `4.*` (no estaba en el stack original; se añadió para poder mockear interfaces del Application layer en pruebas unitarias — confirmar si prefieren otra librería o ninguna).
- `TechAsset.Api.IntegrationTests`: `Microsoft.AspNetCore.Mvc.Testing` `10.0.*` (WebApplicationFactory) y `Testcontainers.PostgreSql` `4.*`.

## ⚠️ Nota importante sobre FluentAssertions

Desde la versión 8, **FluentAssertions cambió su modelo de licencia**: dejó de ser completamente libre y ahora requiere una licencia comercial de pago (Xceed) para uso en organizaciones con fines de lucro por encima de cierto umbral. Por eso se fijó explícitamente en `7.*` (última major bajo licencia libre/Apache), para evitar que un restore futuro arrastre sin querer la v8+.

Antes de continuar, Devbot debería confirmar una de estas opciones:
1. Mantenerse en FluentAssertions 7.x indefinidamente (sin nuevas features, pero sin costo).
2. Evaluar y pagar la licencia comercial de FluentAssertions 8+.
3. Migrar a una alternativa gratuita con API casi idéntica, como **AwesomeAssertions** (fork comunitario mantenido bajo licencia Apache 2.0) o **Shouldly**.

## Siguiente paso recomendado

Ejecutar `dotnet restore` (y opcionalmente `dotnet list package --outdated`) sobre `backend/TechAsset.sln` en tu máquina, luego reemplazar las versiones flotantes por los números exactos resueltos, para builds reproducibles en CI (Azure Pipelines).

## Nota adicional: formato de solución `.slnx`

El SDK de .NET 10 genera por defecto el nuevo formato **`.slnx`** (XML simplificado) en lugar del clásico `.sln`. Es compatible con Visual Studio 2022 (17.10+), Rider y VS Code con C# Dev Kit actualizados. Si su toolchain de CI/CD o algún desarrollador usa una versión más antigua que no lo soporte, se puede regenerar en formato clásico con `dotnet sln migrate` o recreando con `dotnet new sln --format sln`.
