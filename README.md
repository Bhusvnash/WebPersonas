# WedPersonas

## Descripción

Aplicación web desarrollada con ASP.NET Core MVC para gestionar un directorio de personas (listado, búsqueda por ID, creación, edición y eliminación) conectada a Microsoft SQL Server.

## Stack

- .NET 10 (`net10.0`) / C#
- ASP.NET Core MVC (Razor Views)
- `Microsoft.Data.SqlClient` 7.1.1 (ADO.NET)
- Microsoft SQL Server (T-SQL)
- Bootstrap y jQuery (`WedPersonas/wwwroot/lib`)

## Cómo ejecutar

1. Clona el repositorio:

```bash
git clone https://github.com/Bhusvnash/WebPersonas.git
cd WebPersonas
```

2. Ejecuta el script SQL [migrations/001_create_personas_table.sql](migrations/001_create_personas_table.sql) en tu instancia de SQL Server para crear la tabla `dbo.personas`.

3. Crea el archivo `.env` en la raíz del proyecto a partir de `.env.example` y configura tu cadena de conexión:

```bash
cp .env.example .env
```

Edita `DB_CONNECTION_STRING` con los datos reales de tu servidor SQL Server (también puedes definir `ConnectionStrings:DefaultConnection` por variables de entorno o configuración de ASP.NET Core).

4. Ejecuta la aplicación:

```bash
dotnet run --project WedPersonas/WedPersonas.csproj
```

En entorno de desarrollo (`WedPersonas/Properties/launchSettings.json`), la aplicación queda disponible por defecto en `http://localhost:5038` (perfil `http`) o `https://localhost:7200;http://localhost:5038` (perfil `https`).
