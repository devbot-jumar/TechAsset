# Entorno local de base de datos

Levanta PostgreSQL (y pgAdmin) para desarrollo local con Docker Compose.

## Uso

```bash
cd docker
cp .env.example .env      # solo la primera vez
docker compose up -d
```

- Postgres queda disponible en `localhost:5432` (usuario/BD/clave definidos en `.env`, por defecto `techasset` / `techasset` / `techasset_dev_password`).
- pgAdmin queda disponible en [http://localhost:5050](http://localhost:5050) (login por defecto `admin@techasset.local` / `admin`, definido en `.env`). Al entrar, registra un nuevo servidor apuntando a host `postgres`, puerto `5432` (nombre interno del contenedor, no `localhost`, porque pgAdmin corre dentro de la misma red de Docker Compose).

Para apagar y borrar los contenedores (los datos persisten en los volúmenes con nombre `techasset_pgdata` / `techasset_pgadmin_data`):

```bash
docker compose down
```

Para borrar también los datos (reinicio completo de la base):

```bash
docker compose down -v
```

## Conexión desde el backend

`backend/src/TechAsset.Api/appsettings.Development.json` ya trae la cadena de conexión por defecto que coincide con los valores por defecto de este `docker-compose.yml`:

```
Host=localhost;Port=5432;Database=techasset;Username=techasset;Password=techasset_dev_password
```

Esta contraseña es únicamente para desarrollo local. En cualquier otro entorno (staging, producción) la cadena de conexión debe venir de variables de entorno o un gestor de secretos (Azure Key Vault, App Configuration, etc.), nunca de un archivo versionado.

## Nota: PostgreSQL 18+ cambia dónde monta el volumen de datos

A partir de la imagen oficial `postgres:18`, el contenedor espera el volumen en `/var/lib/postgresql` (no en `/var/lib/postgresql/data` como en versiones anteriores) — organiza los datos internamente por versión mayor, al estilo `pg_ctlcluster`. El `docker-compose.yml` ya está corregido con la ruta nueva. Si en algún momento ves el error `these Docker images are configured to store database data in a format which is compatible with "pg_ctlcluster"...`, es este mismo problema: revisa que el volumen esté montado en `/var/lib/postgresql` y no en su subcarpeta `data`.
