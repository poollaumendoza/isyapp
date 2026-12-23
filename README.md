# IsyApp

Escritorio remoto propio para uso personal. Windows, conexión por internet. .NET 10, Clean Architecture.

## Proyectos
| Proyecto | Contenido | Estado |
|---|---|---|
| IsyApp.Domain | Entidades y reglas | Hecho |
| IsyApp.Application | Casos de uso y puertos | Hecho |
| IsyApp.Shared | Mensajes de pantalla y entrada | Inicial |
| IsyApp.Infrastructure | SQL Server con ADO.NET y SP | Hecho, sin probar contra SQL Server |
| IsyApp.Server | ASP.NET Core + SignalR | Pendiente |
| IsyApp.Host / IsyApp.Viewer | WPF, captura e input | Pendiente |

## Acceso
1. Cada equipo se registra con su clave pública.
2. El Host muestra un código de un solo uso (5 minutos, 5 intentos).
3. El Viewer lo ingresa una vez y queda como equipo de confianza.
4. Desde entonces entra sin aprobación manual, hasta que se revoque.

## Pendiente de seguridad (Server)
- Autenticar cada conexión firmando un reto con la clave privada del equipo.
- Los casos de uso asumen que el identificador del equipo que llama ya fue autenticado.
- TLS obligatorio y límite de peticiones por IP.
- Cortar las sesiones activas al revocar un Viewer.
- Indicador visible en el Host mientras haya una sesión.

## Compilar
    dotnet build

## Base de datos
Crear una base vacía y ejecutar `database/001_schema.sql` (SSMS o sqlcmd).
