# INtra — Portal de Recursos Humanos

Portal interno de RH de INtrade (Blazor Server, .NET 10, SQL Server).

## Qué incluye
- Formatos de RH: Evaluación anual (FR-RH-001), Autoevaluación (FR-RH-002), Bitácora de desempeño (FR-RH-003) y Dictamen de revisión salarial (FR-RH-004), con impresión igual al formato oficial.
- Expediente por empleado, salidas y retardos, avisos (correo y Teams), directorio, notificaciones, usuarios y respaldos.

## Requisitos
- .NET 10 SDK
- SQL Server con la base `EvaluacionesRH` (las tablas se crean/actualizan solas con las migraciones al arrancar).

## Configuración
Los secretos **no** van en el repositorio:

```powershell
dotnet user-secrets set "Correo:Contrasena" "..."
dotnet user-secrets set "Teams:WebhookAvisos" "..."
```

En el servidor se usan variables de entorno (`Correo__Contrasena`, `Teams__WebhookAvisos`) y un `appsettings.Production.json` basado en `appsettings.Production.ejemplo.json`.

## Instalación en el servidor
1. Publicar la app:
   ```powershell
   dotnet publish -c Release -o publicar
   ```
2. Copiar la carpeta `publicar` al servidor y hospedarla en IIS (con el *ASP.NET Core Hosting Bundle* de .NET 10) o como servicio de Windows.
3. Crear `appsettings.Production.json` a partir de `appsettings.Production.ejemplo.json` con la cadena de conexión, la dirección real de la app (`App:UrlBase`) y los datos del correo.
4. Definir las variables de entorno `Correo__Contrasena` y `Teams__WebhookAvisos`.
5. Al arrancar, la app crea o actualiza sola las tablas de la base `EvaluacionesRH`.
