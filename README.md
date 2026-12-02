# Distill-Feed

RSS reader with an ASP.NET Core Web API and an ASP.NET Core Razor Pages frontend.
The repository intentionally contains only those two applications.

## Requirements

- .NET 8 SDK
- Internet access when refreshing RSS feeds

## Run locally

From the repository root, build both applications:

```bash
dotnet build Distill-Feed.sln
```

Start the API in one terminal:

```bash
dotnet run --project Api/RssAgregator.Api/RssAgregator.Api.csproj --launch-profile http
```

The API listens on `http://localhost:5136`; Swagger is available at
`http://localhost:5136/swagger`.

Start the Razor frontend in a second terminal:

```bash
dotnet run --project Razor_Frontend/RssAgregator.Web.csproj --launch-profile http
```

Open `http://localhost:5200`. Keep the API and frontend running at the same time.
The frontend's API URL is configured in `Razor_Frontend/appsettings.json` under
`ApiSettings:BaseUrl`.

## Projects

- `Api/RssAgregator.Api`: REST API, RSS refresh, and SQLite persistence.
- `Razor_Frontend`: Razor Pages UI that consumes the API.

The SQLite database is created locally by the API and is intentionally excluded from
version control.
