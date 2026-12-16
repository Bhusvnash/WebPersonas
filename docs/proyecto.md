# Documentación técnica de WedPersonas

## Arquitectura

`WedPersonas` sigue el patrón **Model-View-Controller (MVC)** sobre ASP.NET Core (`.NET 10`), con acceso directo a datos mediante **ADO.NET** (`Microsoft.Data.SqlClient`), sin ORM ni capas intermedias adicionales.

### Estructura del proyecto

- `WedPersonas.slnx`: archivo de solución que referencia `WedPersonas/WedPersonas.csproj`.
- `WedPersonas/Program.cs`: punto de entrada, carga de `.env`, resolución de cadena de conexión, configuración del modelo de datos y definición del pipeline HTTP y enrutamiento (`{controller=Home}/{action=Index}/{id?}`).
- `WedPersonas/Controllers/`:
  - `HomeController`: gestiona la vista inicial (`/Home/Index`), el acceso básico (`/Home/Login` y POST `/Home/Index`), `/Home/Privacy` y `/Home/Error`.
  - `PersonaController`: gestiona las operaciones CRUD y consulta por ID sobre personas (`Index`, `Crear`, `Editar`, `Delete`).
- `WedPersonas/Models/`:
  - `PersonaModel`: entidad de dominio (`Id`, `Nombre`, `Telefono`) y capa de acceso a datos estática con métodos asíncronos (usados por el controlador) y síncronos sobre la tabla `personas`.
  - `ErrorViewModel`: modelo utilizado por la vista `Shared/Error.cshtml`.
- `WedPersonas/Views/`:
  - `Shared/_Layout.cshtml`: layout principal con navegación superior, estilos (`wwwroot/css/site.css`), scripts (`wwwroot/js/site.js`), Bootstrap, jQuery y sección `Sheets`.
  - `Home/`: vistas `Index.cshtml` (formulario de inicio de sesión) y `Privacy.cshtml`.
  - `Persona/`: vistas `Index.cshtml` (tabla, filtro por ID, sheet modal para crear y diálogo de confirmación para eliminar), `Crear.cshtml` y `Editar.cshtml`.
- `migrations/001_create_personas_table.sql`: script T-SQL idempotente que crea la tabla `dbo.personas` (`id BIGINT IDENTITY(1,1) PRIMARY KEY`, `nombre NVARCHAR(250) NOT NULL`, `telefono NVARCHAR(50) NULL`).
- `.env.example` y `.env`: plantilla y configuración local para `DB_CONNECTION_STRING` (`.env` está excluido en `.gitignore`).

### Decisiones de diseño visibles

- **Acceso directo con SQL parametrizado**: todas las consultas en `PersonaModel` usan `SqlConnection`, `SqlCommand` y parámetros (`@id`, `@nombre`, `@telefono`) para evitar inyección SQL.
- **Estado de conexión estático**: `Program.cs` invoca `PersonaModel.Configure(connectionString)` al iniciar la aplicación en lugar de registrar un servicio mediante inyección de dependencias.
- **Protección CSRF en eliminación**: la acción `PersonaController.Delete` exige `[HttpPost]` y `[ValidateAntiForgeryToken]`.
- **Autenticación demostrativa**: `HomeController.Login` valida únicamente una contraseña fija (`"admin123"`) sin persistencia de sesión ni validación en base de datos, y redirige a `Persona/Index`.

---

## Flujo de datos

### 1. Arranque y configuración

1. `Program.cs` ejecuta `LoadDotEnv()`, que busca `.env` en el directorio actual o en el directorio padre y carga sus pares clave-valor en variables de entorno si no existen previamente.
2. `builder.Configuration` resuelve la cadena de conexión buscando primero `ConnectionStrings:DefaultConnection` y luego `DB_CONNECTION_STRING` (si falta ambos, lanza `InvalidOperationException`).
3. `PersonaModel.Configure(connectionString)` guarda la cadena de conexión en memoria estática.
4. Se registran los servicios MVC (`AddControllersWithViews()`) y se mapean archivos estáticos y la ruta por defecto `{controller=Home}/{action=Index}/{id?}`.

### 2. Inicio de sesión (`HomeController`)

1. **GET `/`** o **`/Home/Index`**: `HomeController.Index()` devuelve `Views/Home/Index.cshtml`.
2. **POST `/Home/Login`** (o **POST `/Home/Index`**): recibe `correo` y `password`.
   - Si `password == "admin123"`, redirige (`HTTP 302`) a `Persona/Index`.
   - Si no coincide, asigna `ViewBag.Error` y `ViewBag.Correo` y vuelve a renderizar `Views/Home/Index.cshtml`.

### 3. Listado y búsqueda por ID (`PersonaController.Index`)

1. El cliente solicita **GET `/Persona`** o **GET `/Persona/Index?id={id}`** (desde la navegación o el formulario de búsqueda en `Views/Persona/Index.cshtml`).
2. `PersonaController.Index(long? id)` evalúa si `id.HasValue`:
   - Con `id`: llama a `PersonaModel.GetByIdAsync(id.Value)` (`SELECT * FROM personas WHERE id = @id`) y envuelve el resultado en `List<PersonaModel>` (lista unitaria o vacía).
   - Sin `id`: llama a `PersonaModel.GetAllAsync()` (`SELECT * FROM personas`).
3. El controlador envía `List<PersonaModel>` a `Views/Persona/Index.cshtml` para renderizar la tabla o el estado vacío.

### 4. Creación de persona (`PersonaController.Crear`)

1. **GET `/Persona/Crear`**: devuelve el formulario completo `Views/Persona/Crear.cshtml` (también existe un sheet modal en `Views/Persona/Index.cshtml` que envía al mismo endpoint).
2. **POST `/Persona/Crear`**: el Model Binding de ASP.NET Core construye `PersonaModel` con `Nombre` y `Telefono`.
3. Si `ModelState.IsValid` es verdadero:
   - `PersonaModel.NewPersonaAsync(persona)` abre conexión a SQL Server y ejecuta `INSERT INTO personas (nombre, telefono) VALUES (@nombre, @telefono)`.
   - Redirige a `Persona/Index` para mostrar la lista actualizada.
4. Si el modelo no es válido, devuelve la vista `Crear` con el objeto recibido.

### 5. Edición de persona (`PersonaController.Editar`)

1. **GET `/Persona/Editar/{id}`**: `PersonaController.Editar(long id)` consulta `PersonaModel.GetByIdAsync(id)`.
   - Si no existe, redirige a `Persona/Index`.
   - Si existe, entrega el `PersonaModel` a `Views/Persona/Editar.cshtml` para precargar `Id` (campo oculto), `Nombre` y `Telefono`.
2. **POST `/Persona/Editar`**: el Model Binding reconstruye `PersonaModel` con `Id`, `Nombre` y `Telefono`.
3. Si `ModelState.IsValid` es verdadero:
   - `PersonaModel.UpdateAsync(persona)` ejecuta `UPDATE personas SET nombre = @nombre, telefono = @telefono WHERE id = @id`.
   - Redirige a `Persona/Index`.

### 6. Eliminación de persona (`PersonaController.Delete`)

1. En `Views/Persona/Index.cshtml`, el formulario de eliminación envía **POST `/Persona/Delete/{id}`** junto con el token anti-CSRF generado por el Tag Helper `asp-action="Delete"`.
2. `PersonaController.Delete(long id)` valida `[ValidateAntiForgeryToken]` y llama a `PersonaModel.DeleteAsync(id)` (`DELETE FROM personas WHERE id = @id`).
3. Si no se afectó ninguna fila (`!eliminado`), devuelve `NotFound()` (`HTTP 404`); si se eliminó, redirige a `Persona/Index`.
