# Control de Temperaturas Backend

API REST construida con ASP.NET Core 8, Entity Framework Core y SQL Server. Proporciona los endpoints para administrar formularios de control de temperatura y sus registros asociados.

## Requisitos previos
- [.NET SDK 8.0](https://dotnet.microsoft.com/download)
- SQL Server (localdb, Express o instancia remota)
- Acceso al script inicial de base de datos y permisos de creación/alteración

## Proyectos incluidos
- `ControlTemperaturas.API` proyecto Web API (punto de entrada)
- `ControlTemperaturas.Application` capa de servicios, DTOs y contratos
- `ControlTemperaturas.Infrastructure` EF Core, repositorios y Unit of Work
- `ControlTemperaturas.Domain`  entidades de dominio
- `ControlTemperaturas.Tests` pruebas unitarias e integraciones con xUnit

## Configuraci�n inicial
1. Clonar el repositorio y ubicarte en `ControlTemperaturas/`.
2. Revisar `ControlTemperaturas.API/appsettings.json` y actualizar la cadena de conexión `DefaultConnection` con tus credenciales de SQL Server.
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=.;Database=ControlTemperaturas;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```
3. Crear la base de datos y las tablas. Puedes ejecutar los scripts SQL que se incluyen en la carpeta raíz (por ejemplo, `baseDatos.sql`)

## Ejecución en desarrollo
```bash
# Restaurar dependencias
 dotnet restore

# Compilar la solución
 dotnet build

# Lanzar la API (desde la carpeta ControlTemperaturas.API)
 dotnet run
```
La API quedará disponible por defecto en `https://localhost:7111` y `http://localhost:5113` (ajustado por ASP.NET).

## Variables y ajustes
- Cambia la política CORS en `Program.cs` si tu frontend corre en un dominio distinto.
- Usa `dotnet user-secrets` para almacenar credenciales sensibles en desarrollo:
  ```bash
  cd ControlTemperaturas.API
  dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=...;Database=...;User Id=...;Password=...;TrustServerCertificate=True;"
  ```

## Pruebas automatizadas
```bash
cd ControlTemperaturas
 dotnet test
```
Se incluyen pruebas unitarias para los servicios de aplicación y pruebas de integración para los repositorios utilizando una base de datos en memoria.

## Despliegue
- Publica la API con `dotnet publish -c Release` y hospeda el artefacto en IIS, Azure App Service o contenedores.
- Asegúrate de configurar las variables de entorno (conexión a SQL Server, URL permitidas por CORS, etc.) en el entorno de destino.

## Notas
- Si agregas nuevas entidades o cambios de esquema, crea y aplica migraciones con `dotnet ef migrations add` / `dotnet ef database update`.
- Mantén sincronizados los contratos (`DTOs`) con el frontend; cualquier cambio debe reflejarse en `src/types/index.ts` del proyecto Vue.
