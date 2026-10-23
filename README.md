# ApiBee

Aplicación de escritorio en Windows Forms (.NET 10) para la gestión integral de apiarios, colmenas, clientes, rentas de polinización, retiros de enjambres, inventario de productos apícolas, ventas, facturación y reportes.

## Requisitos del sistema

- **Sistema operativo:** Windows 10 o Windows 11 (64 bits).
- **Runtime / SDK:** .NET 10 Desktop Runtime (o SDK 10.0+ para compilar).
- **Base de datos:** SQL Server Express (2016 o superior), instancia por defecto `(local)\SQLEXPRESS` con autenticación integrada de Windows.

## Instalación de la base de datos

El esquema completo y corregido se encuentra en [`Database/ApiBee_schema.sql`](Database/ApiBee_schema.sql). Para crear la base de datos desde PowerShell:

```powershell
sqlcmd -S "(local)\SQLEXPRESS" -E -C -b -i "Database\ApiBee_schema.sql"
```

- **Usuario inicial:** `Dagoberto007`
- **Contraseña inicial:** `dagpulo007` (almacenada con hash `PBKDF2-SHA256`).

## Configuración

Las cadenas de conexión pueden ajustarse sin recompilar editando el archivo `appsettings.json` ubicado junto al ejecutable (`ApiBee/appsettings.json`):

```json
{
  "ConnectionStrings": {
    "ApiBee": "Data Source=(local)\\SQLEXPRESS;Initial Catalog=APIBEE;Integrated Security=True;Encrypt=True;TrustServerCertificate=True",
    "Master": "Data Source=(local)\\SQLEXPRESS;Initial Catalog=MASTER;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"
  }
}
```

## Registro de errores (Logs)

Los errores inesperados se registran automáticamente en:
`%LocalAppData%\ApiBee\logs\apibee-AAAAMMDD.log`

## Compilación y ejecución

```powershell
dotnet run --project ApiBee\ApiBee.csproj
```
