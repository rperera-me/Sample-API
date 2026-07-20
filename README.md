# SampleAPI

A city temperature API built with ASP.NET Core 9 (Clean Architecture: `Api` / `Application` / `Domain` / `Infrastructure`). Requests are served from a SQL Server cache table; on a cache miss the API fetches the current temperature from [OpenWeatherMap](https://openweathermap.org/current), persists it, and returns it.

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- SQL Server (Express, Developer, or full edition) reachable from your machine
- An [OpenWeatherMap](https://openweathermap.org/api) API key (free tier works)

## 1. Clone and restore

```bash
git clone <repo-url>
cd SampleAPI
dotnet restore
```

## 2. Create the database

The schema script is idempotent — safe to run more than once. It creates the `sampleAPI_db` database and the `dbo.CityTemps` table.

Using `sqlcmd` against a local SQL Server Express instance (Windows Authentication):

```bash
sqlcmd -S localhost\SQLEXPRESS -E -i db/init/schema.sql
```

Against any other SQL Server instance (SQL Authentication):

```bash
sqlcmd -S <server> -U <username> -P <password> -i db/init/schema.sql
```

## 3. Configure the database connection

The default connection string in [src/Api/appsettings.json](src/Api/appsettings.json) targets a local SQL Express instance with Windows Authentication:

```
Data Source=localhost\SQLEXPRESS;Initial Catalog=sampleAPI_db;Integrated Security=True;TrustServerCertificate=True;
```

If your database lives elsewhere, override it with the `ConnectionStrings__WeatherDb` environment variable instead of editing `appsettings.json` (ASP.NET Core maps `__` to a config section separator):

```bash
# bash / macOS / Linux
export ConnectionStrings__WeatherDb="Server=<server>,1433;Database=sampleAPI_db;User Id=<user>;Password=<password>;TrustServerCertificate=True;"
```

```powershell
# PowerShell
$env:ConnectionStrings__WeatherDb = "Server=<server>,1433;Database=sampleAPI_db;User Id=<user>;Password=<password>;TrustServerCertificate=True;"
```

## 4. Configure the OpenWeatherMap API key

The API key is **not** stored in `appsettings.json`. Set it via the `OpenWeatherMap__ApiKey` environment variable before running the app:

```bash
# bash / macOS / Linux
export OpenWeatherMap__ApiKey="<your-openweathermap-api-key>"
```

```powershell
# PowerShell
$env:OpenWeatherMap__ApiKey = "<your-openweathermap-api-key>"
```

Alternatively, for local development only, you can store it with the .NET user-secrets tool so it's never committed:

```bash
cd src/Api
dotnet user-secrets init
dotnet user-secrets set "OpenWeatherMap:ApiKey" "<your-openweathermap-api-key>"
```

## 5. Build

```bash
dotnet build SampleAPI.sln
```

## 6. Run tests

```bash
dotnet test SampleAPI.sln
```

## 7. Run the API

```bash
dotnet run --project src/Api
```

The API listens on `http://localhost:5000` (see [src/Api/Properties/launchSettings.json](src/Api/Properties/launchSettings.json)). In the `Development` environment, Swagger UI is available at:

```
http://localhost:5000/swagger
```

## Endpoints

| Method | Route                          | Description                                                              |
|--------|---------------------------------|---------------------------------------------------------------------------|
| GET    | `/api/CityTemperature?page=&pageSize=` | Returns cached weather records (paged, from the database only).   |
| GET    | `/api/CityTemperature/{id}`     | Returns a record by OpenWeatherMap city id — served from cache, or fetched from OpenWeatherMap, cached, and returned. |

## Environment variable summary

| Variable                        | Purpose                                              | Required |
|----------------------------------|-------------------------------------------------------|----------|
| `OpenWeatherMap__ApiKey`         | OpenWeatherMap API key                                 | Yes      |
| `ConnectionStrings__WeatherDb`   | Overrides the SQL Server connection string             | No (defaults to local SQL Express) |
| `ASPNETCORE_ENVIRONMENT`         | ASP.NET Core environment (`Development` enables Swagger UI) | No (defaults to `Production` outside `dotnet run`) |
